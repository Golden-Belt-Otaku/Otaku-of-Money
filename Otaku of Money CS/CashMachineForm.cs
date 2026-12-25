using System;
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
        private const int ClickGuardMilliseconds = 600;
        private readonly System.Diagnostics.Stopwatch sinceStepChange = System.Diagnostics.Stopwatch.StartNew();
        private bool firstClick = true;

        public CashMachineForm(CashMachine machine, int turn)
        {
            InitializeComponent();
            this.machine = machine;

            Text = "Cash Machine - Turn " + turn;
            MachineName.Text = GameText.MachineTitle(machine);
            CashMachine.Text = GameText.Yen(0);
            Status.Text = "Press Start when the contestant is ready.";
        }

        /// <summary>What the contestant banked from this machine, in thousands of yen.</summary>
        public int BankedAmount { get; private set; }

        /// <summary>True once the machine has shut off and the turn can be scored.</summary>
        public bool Finished { get { return step == Step.Finished; } }

        private void CashMachineForm_Load(object sender, EventArgs e)
        {
            // show the Cash Machine on the Player Screen
            Game.Viewer.ShowMachine(machine);
        }

        private void MasterButton_Click(object sender, EventArgs e)
        {
            if (!firstClick && sinceStepChange.ElapsedMilliseconds < ClickGuardMilliseconds) return;
            firstClick = false;
            sinceStepChange.Restart();

            switch (step)
            {
                case Step.Ready:
                    // start the MoneyClock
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

        /// <summary>The window cannot be closed (Alt+F4) while the machine is running: the turn would be lost.</summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && step != Step.Finished)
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
            sinceStepChange.Restart();

            string result;
            if (stopped && BankedAmount > 0)
            {
                result = "The machine held " + GameText.Yen(machine.Amount) + ".  Banked " + GameText.Yen(BankedAmount) + ".";
            }
            else if (stopped)
            {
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
