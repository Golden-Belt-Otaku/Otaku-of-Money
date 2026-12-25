using System;
using System.Drawing;
using System.Windows.Forms;

namespace OtakuOfMoney
{
    /// <summary>
    /// The host's score board. It runs the game: it opens the cash machines, scores every turn,
    /// judges the questions on turns 3, 6 and 9 and keeps the Player Screen up to date.
    /// </summary>
    public partial class MoneyScoreForm : GameForm
    {
        private readonly GameSession session;
        private readonly Label[] moneyLabels;
        private CashMachinesForm cashMachines;
        private bool leavingToEnterHost;

        // Windows open and close under the mouse on this screen: see ClickGuard.
        private readonly ClickGuard clickGuard = new ClickGuard();

        public MoneyScoreForm()
        {
            InitializeComponent();
            session = Game.Session;
            moneyLabels = new[] { Money1, Money2, Money3, Money4, Money5, Money6, Money7, Money8, Money9, Money10 };

            // Yes, No, Go On, Quit and the other buttons that decide something are DecisionButtons:
            // they never have the keyboard focus, so a key meant for the cash machine cannot press them.

            Game.AddViewerMenu(TopMenu, ReportToHost);
        }

        /// <summary>
        /// A message for the host. While a cash machine is running no message box is opened: it would
        /// lock the STOP button while the machine goes on counting.
        /// </summary>
        private void ReportToHost(string message)
        {
            if (session.Phase == GamePhase.MachineRunning)
            {
                StatusLabel.Text = message;
            }
            else
            {
                MessageBox.Show(this, message, "Game Viewing Screen", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                clickGuard.Restart();
            }
        }

        private void MoneyScoreForm_Load(object sender, EventArgs e)
        {
            // put the score board on the left of the screen and the Cash Machines beside it
            Rectangle area = Screen.FromControl(this).WorkingArea;
            Location = new Point(area.Left + 10, area.Top + 10);

            // open up the cash Machines
            cashMachines = new CashMachinesForm(session);
            cashMachines.MachineChosen += CashMachines_MachineChosen;
            cashMachines.Location = new Point(Math.Min(Right + 6, Math.Max(area.Left, area.Right - cashMachines.Width)), Top);
            cashMachines.Show(this);

            clickGuard.Restart();
            RefreshBoard();
        }

        /// <summary>The contestant selected a cash machine: the host starts it.</summary>
        private void CashMachines_MachineChosen(int machineIndex)
        {
            if (session.Phase != GamePhase.ChoosingMachine) return;

            // the second click of a double click on "Back to the Scores" lands on the machine under it
            if (clickGuard.TooSoon) return;

            CashMachine machine = session.BeginTurn(machineIndex);
            RefreshBoard(updateViewer: false);

            var machineWindow = new CashMachineForm(machine, session.CurrentTurn);
            machineWindow.FormClosed += (s, e) =>
            {
                // When the machine closes with the score board, with the program or with Windows, the
                // game is ending and there is nothing to score. Every other close is the turn's end.
                if (IsDisposed ||
                    e.CloseReason == CloseReason.FormOwnerClosing ||
                    e.CloseReason == CloseReason.ApplicationExitCall ||
                    e.CloseReason == CloseReason.WindowsShutDown) return;
                clickGuard.Restart();

                if (machineWindow.Cancelled)
                {
                    // wrong machine: it goes back in play and the contestant chooses again
                    session.CancelTurn();
                }
                else if (machineWindow.Finished)
                {
                    // transfer Banked Amount to Game Board
                    session.CompleteTurn(machineWindow.BankedAmount);
                }
                else
                {
                    return;
                }

                RefreshBoard();

                // The keyboard comes to the score board, where no key does anything. Windows would
                // otherwise give it to the window the host clicked last, the Cash Machines.
                Activate();

                // drawing both screens took part of the guard time: it counts from the finished board
                clickGuard.Restart();
            };

            // put the running machine in the middle of the Cash Machines window
            Rectangle over = cashMachines.Bounds;
            machineWindow.StartPosition = FormStartPosition.Manual;
            machineWindow.Location = new Point(over.Left + (over.Width - machineWindow.Width) / 2,
                                               over.Top + (over.Height - machineWindow.Height) / 2);
            machineWindow.Show(this);
        }

        /// <summary>Shows the state of the game on the score board, the Cash Machines and the Player Screen.</summary>
        private void RefreshBoard(bool updateViewer = true)
        {
            bool gameOver = session.Phase == GamePhase.GameOver;

            Prize.Text = GameText.Dollars(session.Winnings);
            Target.Text = GameText.Yen(session.Target);
            Banked.Text = GameText.Yen(session.Banked);
            Needed.Text = GameText.Yen(session.Needed);
            Avgerage.Text = GameText.YenExact(session.AverageNeededYen);
            StillPossible.Text = GameText.Yen(session.MaxStillPossible);

            // the average and the amount still possible mean nothing once the game is over
            AverageYen.Visible = !gameOver;
            Avgerage.Visible = !gameOver;
            StillPossibleYen.Visible = !gameOver;
            StillPossible.Visible = !gameOver;

            for (int turn = 1; turn <= moneyLabels.Length; turn++)
            {
                int? banked = session.BankedOnTurn(turn);
                string mark = GameSession.IsQuestionTurn(turn) ? " Q" : "";
                moneyLabels[turn - 1].Text = turn + mark + ":  " + (banked.HasValue ? GameText.Yen(banked.Value) : "-");
            }

            // question turn without an answer key: was the machine a correct answer?
            bool judging = session.Phase == GamePhase.HostJudgement;
            Yes.Visible = judging;
            No.Visible = judging;

            // after a question turn with cash: quit or go on
            bool deciding = session.Phase == GamePhase.GoOnOrQuit;
            PlayOn.Visible = deciding;
            WalkAway.Visible = deciding;
            WalkAway.Text = "Quit with " + GameText.Dollars(session.CashPrize);
            PlayOn.Text = "Go On for " + GameText.Dollars(GameSession.GrandPrize);

            // after a quit: play on with no risk (if time permits) or reveal the Cash Machines
            bool quit = session.CanStartNoRiskPlay;
            NoRiskPlay.Visible = quit;
            RevealMachines.Visible = quit;

            // leaving asks a question, and a question box would lock the running machine's STOP button
            EnterHostButton.Enabled = session.Phase != GamePhase.MachineRunning;

            string summary = GameText.LastTurnSummary(session);
            StatusLabel.Text = GameText.Headline(session) + (summary.Length > 0 ? "\n" + summary : "");

            if (cashMachines != null && !cashMachines.IsDisposed)
            {
                cashMachines.RefreshMachines();
            }

            // No button keeps the keyboard focus between decisions: a key that is still held down from
            // working the cash machine must not answer the next question.
            ActiveControl = null;

            if (updateViewer)
            {
                // show Money score info on player view
                Game.Viewer.ShowBoard(session);
            }
        }

        private void Yes_Click(object sender, EventArgs e)
        {
            if (clickGuard.TooSoon) return;
            session.ApplyHostJudgement(true);
            RefreshBoard();
        }

        private void No_Click(object sender, EventArgs e)
        {
            if (clickGuard.TooSoon) return;
            session.ApplyHostJudgement(false);
            RefreshBoard();
        }

        private void PlayOn_Click(object sender, EventArgs e)
        {
            if (clickGuard.TooSoon) return;
            session.GoOn();
            RefreshBoard();
        }

        private void WalkAway_Click(object sender, EventArgs e)
        {
            if (clickGuard.TooSoon) return;

            // quitting cannot be taken back
            DialogResult answer = MessageBox.Show(this,
                "The contestant quits with " + GameText.Dollars(session.CashPrize) + ". Is that final?",
                "Quit", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            // the box has closed under the mouse, and after a Yes two new buttons appear
            clickGuard.Restart();
            if (answer != DialogResult.Yes) return;

            session.WalkAway();
            RefreshBoard();
        }

        private void NoRiskPlay_Click(object sender, EventArgs e)
        {
            if (clickGuard.TooSoon) return;

            // the contestant keeps the cash and plays on to see what would have happened
            session.StartNoRiskPlay();
            RefreshBoard();
        }

        private void RevealMachines_Click(object sender, EventArgs e)
        {
            if (clickGuard.TooSoon) return;

            // no time for the no-risk play: show what was in every Cash Machine
            session.DeclineNoRiskPlay();
            RefreshBoard();
        }

        private void EnterHostButton_Click(object sender, EventArgs e)
        {
            if (clickGuard.TooSoon || session.Phase == GamePhase.MachineRunning) return;

            if (session.Phase != GamePhase.GameOver)
            {
                // leaving cannot be taken back: No is the answer Enter and Space give
                DialogResult answer = MessageBox.Show(this,
                    "The game is not over yet. Leave this game and go back to Enter Host?",
                    "Back to Enter Host", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                clickGuard.Restart();
                if (answer != DialogResult.Yes) return;
            }

            // open EnterHost (it puts the logo back on the Player Screen)
            leavingToEnterHost = true;
            new EnterHostForm().Show();

            // close the Money and Machine windows
            Close();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            // opening the board and drawing both screens took part of the guard time
            clickGuard.Restart();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            bool closeRequest = e.CloseReason == CloseReason.UserClosing || e.CloseReason == CloseReason.TaskManagerClosing;
            if (closeRequest && session.Phase == GamePhase.MachineRunning)
            {
                // No question here: a question box would lock the STOP button while the machine goes on
                // counting. A machine that was not started yet can be taken back in its own window.
                e.Cancel = true;
                StatusLabel.Text = "A cash machine is open. Finish it, or take it back in its window, before closing the score board.";
            }
            // closing the score board with its X or with File - Exit ends the program:
            // ask first while a game is being played
            else if (e.CloseReason == CloseReason.UserClosing && !leavingToEnterHost && session.Phase != GamePhase.GameOver)
            {
                DialogResult answer = MessageBox.Show(this,
                    "The game is not over yet. Close the score board and end the program?",
                    "Money Score", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                clickGuard.Restart();
                if (answer != DialogResult.Yes) e.Cancel = true;
            }

            // the Cash Machines windows are owned by this window and close with it
            base.OnFormClosing(e);
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // the same way out as the X: it asks first while a game is being played,
            // and the program ends when this last host window has closed
            Close();
        }
    }
}
