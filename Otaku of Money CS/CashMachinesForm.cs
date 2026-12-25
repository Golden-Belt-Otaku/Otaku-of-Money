using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OtakuOfMoney
{
    /// <summary>The host's window with the twenty cash machines the contestant can choose from.</summary>
    public partial class CashMachinesForm : Form
    {
        private readonly GameSession session;
        private readonly Button[] machineButtons = new Button[GameSession.MachineCount];

        public CashMachinesForm(GameSession session)
        {
            InitializeComponent();
            this.session = session;
            BuildMachineButtons();
        }

        /// <summary>Raised with the machine index (0 to 19) when the host clicks a cash machine.</summary>
        public event Action<int> MachineChosen;

        /// <summary>Creates CashMachine1 ... CashMachine20, four across and five down.</summary>
        private void BuildMachineButtons()
        {
            MachineGrid.SuspendLayout();
            for (int i = 0; i < machineButtons.Length; i++)
            {
                CashMachine machine = session.Machines[i];
                // a DecisionButton: a key meant for the running cash machine must not choose the next one
                var button = new DecisionButton
                {
                    Name = "CashMachine" + machine.Number,
                    Text = machine.Number + "\n" + machine.Name,
                    Dock = DockStyle.Fill,
                    Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0),
                    Margin = new Padding(4),
                    Tag = i,
                    UseVisualStyleBackColor = true,
                    // the machine names are text, not menu shortcuts
                    UseMnemonic = false
                };
                button.Click += CashMachine_Click;
                machineButtons[i] = button;
                MachineGrid.Controls.Add(button, i % MachineGrid.ColumnCount, i / MachineGrid.ColumnCount);
            }
            MachineGrid.ResumeLayout();
        }

        /// <summary>Only the score board closes this window; Alt+F4 on it is ignored.</summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing || e.CloseReason == CloseReason.TaskManagerClosing)
            {
                e.Cancel = true;
            }
            base.OnFormClosing(e);
        }

        private void CashMachine_Click(object sender, EventArgs e)
        {
            int index = (int)((Button)sender).Tag;
            Action<int> handler = MachineChosen;
            if (handler != null)
            {
                handler(index);
            }
        }

        /// <summary>
        /// Shows the machines that are still in play. On a question turn the question is shown and,
        /// for the host only, the machines that are a correct answer are marked in green.
        /// </summary>
        public void RefreshMachines()
        {
            bool selectable = session.Phase == GamePhase.ChoosingMachine;

            for (int i = 0; i < machineButtons.Length; i++)
            {
                CashMachine machine = session.Machines[i];
                Button button = machineButtons[i];

                // hide the Cash Machines that have been played
                button.Visible = !machine.Used;
                button.Enabled = selectable;
                button.Text = machine.Number + "\n" + machine.Name;
                button.BackColor = SystemColors.Control;
                button.UseVisualStyleBackColor = true;

                if (session.AmountsRevealed)
                {
                    // the game is over: reveal what was in every Cash Machine
                    button.Text = GameText.MachineTitle(machine) + "\n" + GameText.Yen(machine.Amount) +
                                  (machine.Used ? "\n(played)" : "");
                    button.Visible = true;

                    if (session.CouldAlsoHaveReachedTarget(machine))
                    {
                        // after a win: this machine could have hit the target as well
                        button.Text = GameText.MachineTitle(machine) + "\n" + GameText.Yen(machine.Amount) + " - COULD WIN";
                        button.BackColor = Color.LightGreen;
                    }
                }
                else if (session.FinalMachineKnownToHost && !machine.Used)
                {
                    // after the ninth machine the host knows what is left: victory or defeat
                    bool victory = session.WouldReachTarget(machine);
                    // the verdict goes on the first line so a long name cannot push it off the button
                    button.Text = machine.Number + " - " + GameText.Yen(machine.Amount) +
                                  (victory ? " - VICTORY" : " - DEFEAT") + "\n" + machine.Name;
                    button.BackColor = victory ? Color.LightGreen : Color.LightCoral;
                }
                else if (session.IsCorrectAnswerForPendingQuestion(machine))
                {
                    button.BackColor = Color.LightGreen;
                }
            }

            QuestionLabel.Text = DescribeTurn();
        }

        private string DescribeTurn()
        {
            string text = DescribeTurnCore();

            if (session.LastMachineRunning)
            {
                // host only: what the machine that is running now can do
                CashMachine running = session.ActiveMachine;
                return text + "\nLAST MACHINE (host only): " + GameText.MachineTitle(running) + " holds " +
                       GameText.Yen(running.Amount) + " and the contestant needs " + GameText.Yen(session.Needed) + ": " +
                       (session.WouldReachTarget(running)
                            ? "VICTORY if it is stopped at " + GameText.Yen(session.Needed) + " or more."
                            : "DEFEAT - it does not hold enough.");
            }

            if (!session.FinalMachineKnownToHost) return text;

            // host only: what the last machine can do
            int left = session.Machines.Count(m => !m.Used);
            int winners = session.Machines.Count(m => !m.Used && session.WouldReachTarget(m));
            return text + "\nLAST MACHINE (host only): the contestant needs " + GameText.Yen(session.Needed) + ". " +
                   winners + " of the " + left + " machines left hold enough: green = victory, red = defeat. " +
                   "The contestant must still stop the machine at " + GameText.Yen(session.Needed) + " or more.";
        }

        private string DescribeTurnCore()
        {
            if (session.CanStartNoRiskPlay)
            {
                return "The contestant quit. On the score board: play on with no risk (if time permits) " +
                       "or reveal the cash machines.";
            }
            if (session.Phase == GamePhase.GameOver)
            {
                if (session.TargetReached)
                {
                    int others = session.Machines.Count(session.CouldAlsoHaveReachedTarget);
                    return "Game over. " + (session.NoRiskPlay ? "In the no-risk play the target was reached." : "The target was reached.") +
                           "\nThe amounts in all the cash machines are revealed. " +
                           others + " other machine(s) could also have reached the target on the last turn (green).";
                }
                return "Game over. The target was not reached: the amounts in all the cash machines are revealed.";
            }
            if (session.Phase != GamePhase.ChoosingMachine)
            {
                return "Finish the turn on the score board.";
            }

            string turn = "Turn " + session.CurrentTurn + " of " + GameSession.TurnCount;
            if (session.NoRiskPlay)
            {
                return "NO-RISK PLAY - " + turn + ": the contestant chooses a cash machine. " +
                       "The cash is safe and no more questions are asked.";
            }
            if (!session.QuestionPending)
            {
                return turn + ": the contestant chooses a cash machine.";
            }

            string prize = GameText.Dollars(session.NextCashStep);
            QuestionCard question = session.PendingQuestion;
            if (question == null)
            {
                return turn + " - QUESTION for " + prize + " (no question file loaded).\n" +
                       "Ask your question. After the machine, the score board asks you if the answer was correct.";
            }

            string text = turn + " - QUESTION for " + prize + ":\n" + question.Text + "\n";
            if (!question.HasAnswerKey)
            {
                return text + "No answers in the file. After the machine, the score board asks you if the answer was correct.";
            }

            int stillInPlay = session.Machines.Count(m => !m.Used && question.IsCorrect(m.Number));
            return text + "Correct machines are green (" + stillInPlay + " still in play). " +
                   "The contestant must also bank money on the machine.";
        }
    }
}
