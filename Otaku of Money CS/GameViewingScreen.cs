using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OtakuOfMoney
{
    /// <summary>
    /// The Player Screen that goes on the projector. It shows the logo, the three cash cards,
    /// the score board with the cash machines the contestant can choose from (and the question on
    /// turns 3, 6 and 9), and the cash machine that is running.
    /// </summary>
    public partial class GameViewingScreen : GameForm
    {
        // The size the screen was laid out for; the text grows and shrinks with the window.
        private const float DesignWidth = 1280F;
        private const float DesignHeight = 720F;

        private static readonly Color TileColor = Color.FromArgb(40, 60, 130);
        private static readonly Color UsedTileColor = Color.FromArgb(24, 28, 56);
        private static readonly Color UsedTextColor = Color.FromArgb(90, 96, 130);
        private static readonly Color WinnerTileColor = Color.FromArgb(24, 130, 70);
        private static readonly Color RevealedUsedTextColor = Color.FromArgb(170, 176, 205);

        private readonly Label[] moneyLabels;
        private readonly Label[] choiceLabels;
        private readonly Label[] machineLabels = new Label[GameSession.MachineCount];
        private readonly Dictionary<Control, Font> designFonts = new Dictionary<Control, Font>();
        private readonly List<Font> scaledFonts = new List<Font>();

        private bool fullScreen;
        private int screensSeen = Screen.AllScreens.Length;
        private FormBorderStyle windowedBorder;
        private FormWindowState windowedState;
        private Rectangle windowedBounds;

        public GameViewingScreen()
        {
            InitializeComponent();

            ShowLogo.Image = GameResources.Logo;
            moneyLabels = new[] { Money1, Money2, Money3, Money4, Money5, Money6, Money7, Money8, Money9, Money10 };
            choiceLabels = new[] { Choice1, Choice2, Choice3 };

            BuildMachineLabels();
            RememberDesignFonts(this);
            PlaceOnPlayerMonitor();
            ShowLogoView();

            // a projector that is connected, or lost, during the show
            Microsoft.Win32.SystemEvents.DisplaySettingsChanged += Displays_Changed;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Microsoft.Win32.SystemEvents.DisplaySettingsChanged -= Displays_Changed;
            base.OnFormClosed(e);
        }

        /// <summary>The host keeps the keyboard: showing the Player Screen does not take the focus.</summary>
        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        /// <summary>Creates the twenty cash machine choices, four across and five down.</summary>
        private void BuildMachineLabels()
        {
            MachineGrid.SuspendLayout();
            for (int i = 0; i < machineLabels.Length; i++)
            {
                var label = new Label
                {
                    Name = "MachineChoice" + (i + 1),
                    Text = (i + 1).ToString(),
                    Dock = DockStyle.Fill,
                    Margin = new Padding(5),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Point, 0),
                    BackColor = TileColor,
                    ForeColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    // the machine names are text, not menu shortcuts
                    UseMnemonic = false
                };
                machineLabels[i] = label;
                MachineGrid.Controls.Add(label, i % MachineGrid.ColumnCount, i / MachineGrid.ColumnCount);
            }
            MachineGrid.ResumeLayout();
        }

        /// <summary>The Player Screen stays open for the whole show; it closes with the program.</summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
            }
            base.OnFormClosing(e);
        }

        // ---------------------------------------------------------------- views

        private void ShowView(Control view)
        {
            foreach (Control candidate in new Control[] { ShowLogo, CardPanel, BoardPanel, MachinePanel })
            {
                candidate.Visible = ReferenceEquals(candidate, view);
            }
        }

        /// <summary>Shows the logo of the show.</summary>
        public void ShowLogoView()
        {
            ShowView(ShowLogo);
        }

        /// <summary>Shows the three cash cards for the contestant to choose from.</summary>
        public void ShowCardChoice()
        {
            CardTitle.Text = "Choose your cash card";
            CardTarget.Text = "";
            foreach (Label choice in choiceLabels)
            {
                choice.BackColor = TileColor;
                choice.ForeColor = Color.White;
            }
            ShowView(CardPanel);
        }

        /// <summary>Shows the target on the cash card the contestant picked (card 1, 2 or 3).</summary>
        public void ShowTarget(int cardNumber, int target)
        {
            CardTitle.Text = "Your target";
            CardTarget.Text = GameText.Yen(target);
            for (int i = 0; i < choiceLabels.Length; i++)
            {
                bool chosen = i == cardNumber - 1;
                choiceLabels[i].BackColor = chosen ? Color.Gold : UsedTileColor;
                choiceLabels[i].ForeColor = chosen ? Color.Black : UsedTextColor;
            }
            ShowView(CardPanel);
        }

        /// <summary>
        /// Shows the score board: the cash, the target, what is banked and needed, the amount of every
        /// turn, the cash machines that can still be chosen and, on turns 3, 6 and 9, the question.
        /// </summary>
        public void ShowBoard(GameSession session)
        {
            bool gameOver = session.Phase == GamePhase.GameOver;

            Headline.Text = GameText.Headline(session);
            Prize.Text = GameText.Dollars(session.Winnings);
            Target.Text = GameText.Yen(session.Target);
            Banked.Text = GameText.Yen(session.Banked);
            Needed.Text = GameText.Yen(session.Needed);
            Avgerage.Text = GameText.YenExact(session.AverageNeededYen);

            // the average means nothing once the game is over
            AverageYen.Visible = !gameOver;
            Avgerage.Visible = !gameOver;

            for (int turn = 1; turn <= moneyLabels.Length; turn++)
            {
                int? banked = session.BankedOnTurn(turn);
                string mark = GameSession.IsQuestionTurn(turn) ? " Q" : "";
                moneyLabels[turn - 1].Text = turn + mark + ":  " + (banked.HasValue ? GameText.Yen(banked.Value) : "");
            }

            // the choices of the Cash Machines
            for (int i = 0; i < machineLabels.Length; i++)
            {
                CashMachine machine = session.Machines[i];
                Label label = machineLabels[i];
                if (session.AmountsRevealed)
                {
                    // the game is over: reveal what was in every Cash Machine
                    label.Text = GameText.MachineTitle(machine) + "\n" + GameText.Yen(machine.Amount);
                    if (machine.Used)
                    {
                        label.BackColor = UsedTileColor;
                        label.ForeColor = RevealedUsedTextColor;
                    }
                    else if (session.CouldAlsoHaveReachedTarget(machine))
                    {
                        // after a win: this machine could have hit the target as well
                        label.BackColor = WinnerTileColor;
                        label.ForeColor = Color.White;
                    }
                    else
                    {
                        label.BackColor = TileColor;
                        label.ForeColor = Color.Gold;
                    }
                }
                else if (machine.Used)
                {
                    // played machines stay on the board as an empty, dark place
                    label.Text = machine.Number.ToString();
                    label.BackColor = UsedTileColor;
                    label.ForeColor = UsedTextColor;
                }
                else
                {
                    label.Text = machine.Number + "\n" + machine.Name;
                    label.BackColor = TileColor;
                    label.ForeColor = Color.White;
                }
            }

            // the question for Cash Machine #3, #6 and #9
            if (session.QuestionPending)
            {
                QuestionCard question = session.PendingQuestion;
                ShowQuestion(question != null ? question.Text : "Question time!  Listen to the host.");
            }
            else if (session.TargetReached && session.AmountsRevealed)
            {
                // after a win the bar above the machines explains the green ones
                bool others = session.Machines.Any(session.CouldAlsoHaveReachedTarget);
                ShowQuestion(others
                    ? "The green cash machines could also have reached the target on the last turn."
                    : "No other cash machine could have reached the target on the last turn.");
            }
            else
            {
                ShowQuestion(null);
            }

            ShowView(BoardPanel);
        }

        private void ShowQuestion(string text)
        {
            bool show = !string.IsNullOrEmpty(text);
            Question.Text = show ? text : "";
            Question.Visible = show;

            // give the room of the question back to the cash machines when there is none
            RightLayout.RowStyles[0].Height = show ? 24F : 0F;
            RightLayout.RowStyles[1].Height = show ? 76F : 100F;
        }

        /// <summary>Shows a cash machine that is about to run, starting at ¥0.</summary>
        public void ShowMachine(CashMachine machine)
        {
            MachineName.Text = GameText.MachineTitle(machine);
            CashMachine.Text = GameText.Yen(0);
            CashMachineBanked.Text = "";
            MachineStatus.Text = "";
            ShowView(MachinePanel);
        }

        /// <summary>Updates the amount counting up on the running machine (thousands of yen).</summary>
        public void SetMachineAmount(int thousands)
        {
            CashMachine.Text = GameText.Yen(thousands);
        }

        /// <summary>Shows what the contestant banked when the machine was stopped.</summary>
        public void SetMachineBanked(int thousands)
        {
            CashMachineBanked.Text = "BANKED  " + GameText.Yen(thousands);
        }

        /// <summary>Shows the result once the machine has shut itself off.</summary>
        public void SetMachineStatus(string status)
        {
            MachineStatus.Text = status;
        }

        // ---------------------------------------------------------------- window

        /// <summary>The second monitor (the projector), or null when Windows has only one screen.</summary>
        private static Screen FindPlayerMonitor()
        {
            return Screen.AllScreens.FirstOrDefault(screen => !screen.Primary);
        }

        /// <summary>With a second monitor (the projector), the Player Screen fills it.</summary>
        private void PlaceOnPlayerMonitor()
        {
            MoveToPlayerMonitor();
        }

        /// <summary>
        /// Puts the screen on the second monitor, full screen, wherever it is now. Returns false when
        /// Windows has no second screen (one screen, or the projector set to Duplicate).
        /// </summary>
        public bool MoveToPlayerMonitor()
        {
            Screen projector = FindPlayerMonitor();
            if (projector == null) return false;

            // leave full screen first: it belongs to the screen the window was on
            SetFullScreen(false);
            WindowState = FormWindowState.Normal;
            StartPosition = FormStartPosition.Manual;
            Location = new Point(projector.WorkingArea.Left + 40, projector.WorkingArea.Top + 40);
            SetFullScreen(true, projector);
            return true;
        }

        /// <summary>Full screen on or off, for the host's menu: F11 only works on this window itself.</summary>
        public void ToggleFullScreen()
        {
            SetFullScreen(!fullScreen);
        }

        private void Displays_Changed(object sender, EventArgs e)
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(new Action(FollowTheDisplays));
        }

        /// <summary>
        /// A projector was connected: the screen goes to it. The projector was lost: Windows has put
        /// the screen on the host's monitor, where it must not stay full screen over the host windows.
        /// </summary>
        private void FollowTheDisplays()
        {
            if (IsDisposed) return;

            // Only a second screen that has just appeared moves the window. The event also comes for a
            // change of resolution, and a screen the host placed by hand must stay where it was put.
            int screens = Screen.AllScreens.Length;
            bool projectorAppeared = screensSeen < 2 && screens >= 2;
            screensSeen = screens;

            if (FindPlayerMonitor() != null)
            {
                if (projectorAppeared && Screen.FromControl(this).Primary)
                {
                    MoveToPlayerMonitor();
                }
                else if (fullScreen)
                {
                    // the same monitor, but its size may have changed
                    Bounds = Screen.FromControl(this).Bounds;
                }
                return;
            }

            SetFullScreen(false);

            // the window may have been left where the lost monitor was
            Point centre = new Point(Left + Width / 2, Top + Height / 2);
            if (!Screen.AllScreens.Any(screen => screen.WorkingArea.Contains(centre)))
            {
                Rectangle area = Screen.PrimaryScreen.WorkingArea;
                WindowState = FormWindowState.Normal;
                Location = new Point(area.Left + 40, area.Top + 40);
            }
        }

        private void SetFullScreen(bool enable, Screen screen = null)
        {
            if (enable == fullScreen) return;

            if (enable)
            {
                windowedBorder = FormBorderStyle;

                // a minimised screen must not go back to minimised when full screen is switched off
                windowedState = WindowState == FormWindowState.Minimized ? FormWindowState.Normal : WindowState;
                windowedBounds = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;

                WindowState = FormWindowState.Normal;
                FormBorderStyle = FormBorderStyle.None;
                Bounds = (screen ?? Screen.FromRectangle(windowedBounds)).Bounds;
            }
            else
            {
                FormBorderStyle = windowedBorder;
                Bounds = windowedBounds;
                WindowState = windowedState;
            }

            fullScreen = enable;
        }

        private void GameViewingScreen_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11)
            {
                SetFullScreen(!fullScreen);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape && fullScreen)
            {
                SetFullScreen(false);
                e.Handled = true;
            }
        }

        // ---------------------------------------------------------------- text size

        private void RememberDesignFonts(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                if (child is Label)
                {
                    designFonts[child] = child.Font;
                }
                RememberDesignFonts(child);
            }
        }

        private void GameViewingScreen_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized || designFonts.Count == 0) return;

            float scale = Math.Min(ClientSize.Width / DesignWidth, ClientSize.Height / DesignHeight);
            scale = Math.Max(0.4F, Math.Min(scale, 4F));

            SuspendLayout();
            var replaced = new List<Font>(scaledFonts);
            scaledFonts.Clear();
            foreach (KeyValuePair<Control, Font> entry in designFonts)
            {
                var font = new Font(entry.Value.FontFamily, entry.Value.Size * scale, entry.Value.Style, GraphicsUnit.Point, 0);
                scaledFonts.Add(font);
                entry.Key.Font = font;
            }
            foreach (Font font in replaced)
            {
                font.Dispose();
            }
            ResumeLayout();
        }
    }
}
