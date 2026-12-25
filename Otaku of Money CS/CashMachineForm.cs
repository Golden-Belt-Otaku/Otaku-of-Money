using System;
using System.Drawing;
using System.Windows.Forms;

namespace OtakuOfMoney
{
    /// <summary>
    /// One running cash machine. This single window replaces the twenty windows
    /// OneThousand ... TwentyThousand of the Visual Basic version: the limit comes from the machine.
    /// </summary>
    public partial class CashMachineForm : Form
    {
        private enum Step
        {
            Ready,      // waiting for the host to start the machine
            Counting,   // counting up, the contestant can call "Stop!"
            Stopped,    // stopped in time, waiting to see what is in the machine
            Revealing,  // counting on to the limit of the machine
            Finished    // the machine has shut itself off
        }

        private readonly CashMachine machine;
        private Step step = Step.Ready;
        private int moneyAmount;
        private bool stopped;

        // A second click right after the button changed its meaning is ignored, so a double click on
        // Start cannot stop the machine at once and a late "Stop!" cannot land on the next button.
        // It also covers the moment the window opens: it appears under the mouse, so the second click
        // of a double click on a cash machine would otherwise start this machine.
        private readonly ClickGuard clickGuard = new ClickGuard();

        public CashMachineForm(CashMachine machine, int turn)
        {
            InitializeComponent();
            this.machine = machine;

            Text = "Cash Machine - Turn " + turn;

            // The Designer's size ends up without a title bar (ControlBox is off and the title is set
            // last), so the title bar would otherwise be taken out of it and cut off the lowest button.
            ClientSize = new Size(ClientSize.Width, WrongMachineButton.Bottom + 12);
            MachineName.Text = GameText.MachineTitle(machine);
            CashMachine.Text = GameText.Yen(0);
            Status.Text = "Press Start when the contestant is ready.";
        }

        /// <summary>What the contestant banked from this machine, in thousands of yen.</summary>
        public int BankedAmount { get; private set; }

        /// <summary>True once the machine has shut off and the turn can be scored.</summary>
        public bool Finished { get { return step == Step.Finished; } }

        /// <summary>True when the host took the machine back before starting it: the turn was not played.</summary>
        public bool Cancelled { get; private set; }

        private void CashMachineForm_Load(object sender, EventArgs e)
        {
            // show the Cash Machine on the Player Screen
            Game.Viewer.ShowMachine(machine);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            clickGuard.Restart();
        }

        /// <summary>The host clicked the wrong machine: nothing has happened yet, so it can be taken back.</summary>
        private void WrongMachineButton_Click(object sender, EventArgs e)
        {
            if (clickGuard.TooSoon || step != Step.Ready) return;

            Cancelled = true;
            Close();
        }

        private void MasterButton_Click(object sender, EventArgs e)
        {
            if (clickGuard.TooSoon) return;

            // Until the first 1,000 yen is on the display there is nothing to stop: a click then is a
            // slip of the host and would bank nothing and spend the machine. (It does not restart the
            // guard time either, so a real "Stop!" right after it still counts.)
            if (step == Step.Counting && moneyAmount == 0) return;

            clickGuard.Restart();

            switch (step)
            {
                case Step.Ready:
                    // start the MoneyClock: from here on the machine cannot be taken back
                    WrongMachineButton.Visible = false;
                    step = Step.Counting;
                    MasterButton.Text = "STOP!!!!";
                    Status.Text = "Counting...";
                    MoneyClock.Start();
                    break;

                case Step.Counting:
                    // stop the MoneyClock
                    MoneyClock.Stop();

                    // transfer money amount to Banked Amount
                    stopped = true;
                    BankedAmount = moneyAmount;

                    // show banked amount
                    Banked.Text = GameText.Yen(BankedAmount);
                    BankedYen.Visible = true;
                    Banked.Visible = true;
                    Game.Viewer.SetMachineBanked(BankedAmount);

                    step = Step.Stopped;
                    Status.Text = "Stopped at " + GameText.Yen(BankedAmount) + ".";
                    MasterButton.Text = "What's in the Machine?";
                    break;

                case Step.Stopped:
                    // let the machine run on until it shuts off
                    step = Step.Revealing;
                    MasterButton.Enabled = false;
                    Status.Text = "Counting on to the limit of the machine...";
                    MoneyClock.Start();
                    break;

                case Step.Finished:
                    // close the window; the score board takes over
                    Close();
                    break;
            }
        }

        /// <summary>
        /// The window cannot be closed (Alt+F4, or a close sent by another program) while the machine
        /// is running: the turn would be lost and the score board would wait for it for ever.
        /// </summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            bool fromOutside = e.CloseReason == CloseReason.UserClosing || e.CloseReason == CloseReason.TaskManagerClosing;
            if (fromOutside && step != Step.Finished && !Cancelled)
            {
                e.Cancel = true;
            }
            base.OnFormClosing(e);
        }

        private void MoneyClock_Tick(object sender, EventArgs e)
        {
            if (moneyAmount >= machine.Amount)
            {
                // the machine has reached its limit: it shuts itself off
                MoneyClock.Stop();
                ShutOff();
            }
            else
            {
                // add one thousand
                moneyAmount += 1;

                CashMachine.Text = GameText.Yen(moneyAmount);
                Game.Viewer.SetMachineAmount(moneyAmount);
            }
        }

        private void ShutOff()
        {
            step = Step.Finished;
            clickGuard.Restart();

            string result;
            if (stopped && BankedAmount > 0)
            {
                result = "The machine held " + GameText.Yen(machine.Amount) + ".  Banked " + GameText.Yen(BankedAmount) + ".";
            }
            else if (stopped)
            {
                // cannot happen while STOP is ignored until the first 1,000 yen; kept for a change of that rule
                result = "The machine held " + GameText.Yen(machine.Amount) + ".  Nothing banked.";
            }
            else
            {
                // never stopped in time: no money for this turn
                BankedAmount = 0;
                result = "MACHINE SHUT OFF at " + GameText.Yen(machine.Amount) + ".  Nothing banked.";
            }

            Status.Text = result;
            Game.Viewer.SetMachineStatus(result);

            MasterButton.Text = "Back to the Scores";
            MasterButton.Enabled = true;
            MasterButton.Focus();
        }
    }
}
