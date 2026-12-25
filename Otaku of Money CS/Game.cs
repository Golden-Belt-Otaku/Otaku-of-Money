using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Media;
using System.Reflection;
using System.Windows.Forms;

namespace OtakuOfMoney
{
    /// <summary>
    /// The shared state of the show. This plays the part the default form instances
    /// (CashMachines.cashmachinename, MoneyScore.CashMachinesAmounts ...) played in the Visual Basic version.
    /// </summary>
    internal static class Game
    {
        private static readonly Random Random = new Random();
        private static GameViewingScreen viewer;

        /// <summary>The loaded cash machine names and questions.</summary>
        public static GameData Data { get; set; }

        /// <summary>The game of the current contestant.</summary>
        public static GameSession Session { get; private set; }

        /// <summary>The Player Screen. It is created and shown the first time it is needed.</summary>
        public static GameViewingScreen Viewer
        {
            get
            {
                if (viewer == null || viewer.IsDisposed)
                {
                    viewer = new GameViewingScreen();
                }
                if (!viewer.Visible)
                {
                    viewer.Show();
                }
                return viewer;
            }
        }

        /// <summary>Starts a game for a new contestant: new random machine amounts and cash cards.</summary>
        public static GameSession NewSession()
        {
            Session = new GameSession(Data, Random);
            return Session;
        }

        /// <summary>True when Windows has a second screen for the Game Viewing Screen (Extend, not Duplicate).</summary>
        public static bool HasPlayerScreen
        {
            get { return Screen.AllScreens.Length > 1; }
        }

        /// <summary>
        /// Adds the "Game Viewing Screen" menu to a host window, so the host can put the screen on the
        /// projector or switch its full screen without clicking on the window the audience sees.
        /// <paramref name="report"/> shows a message to the host; without it a message box is used.
        /// </summary>
        public static void AddViewerMenu(MenuStrip menu, Action<string> report = null)
        {
            Form host = menu.FindForm();
            var viewerMenu = new ToolStripMenuItem("Game Viewing Screen");

            // With one screen (or Duplicate) the audience may see the host windows. The menu title says
            // so for as long as it is true, also when the projector is lost in the middle of a game:
            // no message box, because a box would lock the STOP button of a running cash machine.
            Action showScreens = () =>
            {
                // short: a menu title that does not fit in a narrow window is not shown at all
                viewerMenu.Text = HasPlayerScreen ? "Game Viewing Screen" : "Game Viewing Screen - ONLY ONE SCREEN";
                viewerMenu.ForeColor = HasPlayerScreen ? SystemColors.ControlText : Color.Red;
                viewerMenu.ToolTipText = HasPlayerScreen ? "" : "The audience may see this window.";
                menu.ShowItemToolTips = true;
            };
            EventHandler displaysChanged = (sender, e) =>
            {
                if (host.IsHandleCreated && !host.IsDisposed) host.BeginInvoke(showScreens);
            };
            // The click on the menu took the keyboard away from a cash machine that may be counting:
            // it goes back there, so that Space and Enter press STOP again.
            Action returnKeyboard = () =>
            {
                Form machine = host.OwnedForms.OfType<CashMachineForm>().FirstOrDefault();
                (machine ?? host).Activate();
            };

            Microsoft.Win32.SystemEvents.DisplaySettingsChanged += displaysChanged;
            host.FormClosed += (sender, e) => Microsoft.Win32.SystemEvents.DisplaySettingsChanged -= displaysChanged;
            showScreens();

            var toProjector = new ToolStripMenuItem("Send to the projector");
            toProjector.Click += (sender, e) =>
            {
                if (Viewer.MoveToPlayerMonitor())
                {
                    returnKeyboard();
                    return;
                }

                string message = "No second screen was found. Connect the projector and set Windows to Extend " +
                                 "(Windows key + P), not Duplicate.";
                if (report != null)
                {
                    report(message);
                }
                else
                {
                    MessageBox.Show(host, message, "Game Viewing Screen",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                returnKeyboard();
            };

            var fullScreen = new ToolStripMenuItem("Full screen on / off");
            fullScreen.Click += (sender, e) =>
            {
                Viewer.ToggleFullScreen();
                returnKeyboard();
            };

            viewerMenu.DropDownItems.Add(toProjector);
            viewerMenu.DropDownItems.Add(fullScreen);
            menu.Items.Add(viewerMenu);
        }

        /// <summary>Ends the show.</summary>
        public static void ExitShow()
        {
            GameResources.StopTheme();
            Application.Exit();
        }
    }

    /// <summary>
    /// Base class of every window. The program ends when the last visible host window is closed,
    /// like the "When last form closes" shutdown mode of the Visual Basic version.
    /// </summary>
    public class GameForm : Form
    {
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            // The Player Screen does not count: without a host window nobody can run the show.
            bool anotherWindowIsOpen = Application.OpenForms
                .Cast<Form>()
                .Any(form => !ReferenceEquals(form, this) && form.Visible && !(form is GameViewingScreen));

            if (!anotherWindowIsOpen)
            {
                Game.ExitShow();
            }
        }
    }

    /// <summary>
    /// A click that arrives right after a window opened or closed under the mouse is ignored: it is
    /// the second half of a double click that was meant for the window before, not a decision.
    /// </summary>
    internal sealed class ClickGuard
    {
        private const int Milliseconds = 600;
        private readonly System.Diagnostics.Stopwatch since = System.Diagnostics.Stopwatch.StartNew();

        /// <summary>Starts the guard time again.</summary>
        public void Restart()
        {
            since.Restart();
        }

        /// <summary>True while clicks are still ignored.</summary>
        public bool TooSoon
        {
            get { return since.ElapsedMilliseconds < Milliseconds; }
        }
    }

    /// <summary>
    /// A button that decides something in the game. It never takes the keyboard focus, not from a
    /// click, Tab or an arrow key, so Enter and Space cannot press it: it is worked with the mouse.
    /// The host works the cash machine with Enter and Space right before these buttons appear.
    /// </summary>
    public class DecisionButton : Button
    {
        public DecisionButton()
        {
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
        }

        // Should the focus ever be put here from code, Space and Enter still do nothing.
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter) { e.Handled = true; return; }
            base.OnKeyDown(e);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter) { e.Handled = true; return; }
            base.OnKeyUp(e);
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if ((keyData & Keys.KeyCode) == Keys.Enter) return true;
            return base.ProcessDialogKey(keyData);
        }
    }

    /// <summary>The logo and the theme music that are embedded in the program.</summary>
    internal static class GameResources
    {
        private static Image logo;
        private static SoundPlayer themePlayer;

        public static Image Logo
        {
            get
            {
                if (logo == null)
                {
                    using (Stream stream = Open("OtakuOfMoney.Logo.jpg"))
                    {
                        // Copy the picture so the stream can be closed.
                        using (Image original = Image.FromStream(stream))
                        {
                            logo = new Bitmap(original);
                        }
                    }
                }
                return logo;
            }
        }

        public static void PlayTheme()
        {
            if (themePlayer == null)
            {
                themePlayer = new SoundPlayer(Open("OtakuOfMoney.Theme.wav"));
            }
            themePlayer.Play();
        }

        public static void StopTheme()
        {
            if (themePlayer != null)
            {
                themePlayer.Stop();
            }
        }

        private static Stream Open(string name)
        {
            Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
            if (stream == null)
            {
                throw new InvalidOperationException("Missing embedded resource: " + name);
            }
            return stream;
        }
    }

    /// <summary>Wording and number formats shared by the host windows and the Player Screen.</summary>
    internal static class GameText
    {
        /// <summary>Formats thousands of yen: 14 becomes "¥14,000".</summary>
        public static string Yen(int thousands)
        {
            return YenExact(thousands * 1000);
        }

        public static string YenExact(int yen)
        {
            return "¥" + yen.ToString("N0", CultureInfo.InvariantCulture);
        }

        /// <summary>Formats cash: 100 becomes "$100" and 12.5 becomes "$12.50".</summary>
        public static string Dollars(decimal amount)
        {
            string format = amount == decimal.Truncate(amount) ? "0" : "0.00";
            return "$" + amount.ToString(format, CultureInfo.InvariantCulture);
        }

        public static string MachineTitle(CashMachine machine)
        {
            return machine.Number + ". " + machine.Name;
        }

        /// <summary>The one-line message at the top of the score board.</summary>
        public static string Headline(GameSession session)
        {
            string grandPrize = Dollars(GameSession.GrandPrize);

            switch (session.Phase)
            {
                case GamePhase.ChoosingCard:
                    return "Choose a cash card";

                case GamePhase.ChoosingMachine:
                    string turn = "Turn " + session.CurrentTurn + " of " + GameSession.TurnCount;
                    if (session.NoRiskPlay)
                    {
                        return "No-risk play - " + turn + " - your " + Dollars(session.CashPrize) + " is safe";
                    }
                    string prefix = session.LastQuestionCorrect == false ? "Question missed.  " : "";
                    if (session.QuestionPending)
                    {
                        return prefix + turn + " - Question for " + Dollars(session.NextCashStep);
                    }
                    return prefix + turn + " - Choose a cash machine";

                case GamePhase.MachineRunning:
                    return "Turn " + session.CurrentTurn + " of " + GameSession.TurnCount;

                case GamePhase.HostJudgement:
                    return "Was that a correct answer?";

                case GamePhase.GoOnOrQuit:
                    string result = session.LastQuestionCorrect == true ? "Correct!  " : "Question missed.  ";
                    return result + "Quit with " + Dollars(session.CashPrize) + " or go on for " + grandPrize + "?";

                default:
                    switch (session.Outcome)
                    {
                        case GameOutcome.Won:
                            return "TARGET REACHED!  You win " + grandPrize + "!";
                        case GameOutcome.OutOfTurns:
                            return "Out of cash machines.  You leave with " + Dollars(GameSession.ConsolationPrize);
                        case GameOutcome.TargetUnreachable:
                            return "The target can no longer be reached.  You leave with " + Dollars(GameSession.ConsolationPrize);
                        case GameOutcome.WalkedAway:
                            string leave = "You leave with " + Dollars(session.CashPrize);
                            if (!session.NoRiskPlayFinished) return leave;
                            return session.NoRiskOutcome == GameOutcome.Won
                                ? leave + ".  But the target WAS reached!"
                                : leave + ".  Good choice - the target was not reached!";
                        default:
                            return "";
                    }
            }
        }

        /// <summary>What happened on the turn that was just played, for the host.</summary>
        public static string LastTurnSummary(GameSession session)
        {
            CashMachine machine = session.ActiveMachine;
            if (machine == null || !machine.Banked.HasValue) return "";

            string summary = "Turn " + machine.Turn + ": " + MachineTitle(machine) + " held " + Yen(machine.Amount) +
                             " - banked " + Yen(machine.Banked.Value) + ".";

            if (session.NoRiskPlay && session.Phase == GamePhase.GameOver)
            {
                summary += session.NoRiskOutcome == GameOutcome.Won
                    ? "  No-risk play: the target was reached. Quitting cost the " + Dollars(GameSession.GrandPrize) + "."
                    : "  No-risk play: the target was not reached. Quitting was the good choice.";
            }
            else if (session.CanStartNoRiskPlay)
            {
                summary += "  If time permits, play on with no risk to see if quitting was the good choice.";
            }
            else if (GameSession.IsQuestionTurn(machine.Turn ?? 0) && !session.NoRiskPlay)
            {
                if (session.Phase == GamePhase.HostJudgement)
                {
                    summary += "  Question: was the machine a correct answer?";
                }
                else if (session.LastQuestionCorrect == true)
                {
                    // when the turn also ended the game the cash is the $100 or the $10, not the question cash
                    bool cashCounts = session.Phase != GamePhase.GameOver || session.Outcome == GameOutcome.WalkedAway;
                    summary += cashCounts
                        ? "  Question: CORRECT - cash is now " + Dollars(session.CashPrize) + "."
                        : "  Question: CORRECT.";
                }
                else if (machine.Banked.Value == 0)
                {
                    summary += "  Question: MISSED - nothing was banked on the machine.";
                }
                else if (session.LastQuestionCorrect == false)
                {
                    summary += "  Question: MISSED - not a correct answer.";
                }
                // otherwise there is no verdict to report: the contestant went on after the question,
                // or the turn ended the game before the host had to judge the answer
            }

            return summary;
        }
    }
}
