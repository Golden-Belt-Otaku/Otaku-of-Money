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
