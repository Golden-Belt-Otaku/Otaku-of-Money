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
                var button = new Button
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
            if (e.CloseReason == CloseReason.UserClosing)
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

                if (session.AmountsRevealed)
                {
                    // the target was not reached: reveal what was in every Cash Machine
                    button.Text = GameText.MachineTitle(machine) + "\n" + GameText.Yen(machine.Amount) +
                                  (machine.Used ? "\n(played)" : "");
                    button.Visible = true;
                }
                else
                {
                    // hide the Cash Machines that have been played
                    button.Visible = !machine.Used;
                }
                button.Enabled = selectable;

                if (session.IsCorrectAnswerForPendingQuestion(machine))
                {
                    button.BackColor = Color.LightGreen;
                }
                else
                {
                    button.BackColor = SystemColors.Control;
                    button.UseVisualStyleBackColor = true;
                }
            }

            QuestionLabel.Text = DescribeTurn();
        }

        private string DescribeTurn()
        {
            if (session.CanStartNoRiskPlay)
            {
                return "The contestant quit. On the score board: play on with no risk (if time permits) " +
                       "or reveal the cash machines.";
            }
            if (session.Phase == GamePhase.GameOver)
            {
                if (session.NoRiskPlayFinished && session.NoRiskOutcome == GameOutcome.Won)
                {
                    return "Game over. In the no-risk play the target was reached.";
                }
                return session.AmountsRevealed
                    ? "Game over. The target was not reached: the amounts in all the cash machines are revealed."
                    : "Game over.";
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
