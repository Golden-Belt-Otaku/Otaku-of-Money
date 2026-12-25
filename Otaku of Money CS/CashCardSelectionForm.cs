using System;
using System.Windows.Forms;

namespace OtakuOfMoney
{
    public partial class CashCardSelectionForm : GameForm
    {
        private readonly GameSession session;

        // The window opens under the mouse: the second click of a double click on "Game Start"
        // must not choose a cash card (see ClickGuard).
        private readonly ClickGuard clickGuard = new ClickGuard();

        private bool leavingToScoreBoard;

        public CashCardSelectionForm()
        {
            InitializeComponent();
            session = Game.Session;
            Game.AddViewerMenu(TopMenu);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            clickGuard.Restart();
        }

        private void CashCardSelectionForm_Load(object sender, EventArgs e)
        {
            // hide the logo and show the three cash cards on the Player Screen
            Game.Viewer.ShowCardChoice();
        }

        private void Card1_Click(object sender, EventArgs e)
        {
            SwipeCard(0);
        }

        private void Card2_Click(object sender, EventArgs e)
        {
            SwipeCard(1);
        }

        private void Card3_Click(object sender, EventArgs e)
        {
            SwipeCard(2);
        }

        /// <summary>The contestant runs a cash card through the reader: its value becomes the target.</summary>
        private void SwipeCard(int cardIndex)
        {
            if (clickGuard.TooSoon) return;
            session.ChooseCard(cardIndex);

            // set target on screen to display
            Target.Text = GameText.Yen(session.Target);
            TargetYen.Visible = true;
            Target.Visible = true;
            Game.Viewer.ShowTarget(cardIndex + 1, session.Target);

            // hide card buttons
            Card1.Visible = false;
            Card2.Visible = false;
            Card3.Visible = false;

            // show cash machine button
            NextScreenButton.Visible = true;
            NextScreenButton.Focus();
        }

        private void NextScreenButton_Click(object sender, EventArgs e)
        {
            // launch the score board and the cash machines
            new MoneyScoreForm().Show();

            // close Cash card selection
            leavingToScoreBoard = true;
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // closing this last host window ends the program: ask first once the contestant has a target
            if (e.CloseReason == CloseReason.UserClosing && !leavingToScoreBoard && session.Phase != GamePhase.ChoosingCard)
            {
                DialogResult answer = MessageBox.Show(this,
                    "The contestant has chosen a cash card. Close the program and lose this game?",
                    Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes) e.Cancel = true;
            }

            base.OnFormClosing(e);
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // the same way out as the X: the program ends when this last host window has closed
            Close();
        }
    }
}
