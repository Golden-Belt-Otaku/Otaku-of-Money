using System;
using System.Windows.Forms;

namespace OtakuOfMoney
{
    public partial class CashCardSelectionForm : GameForm
    {
        private readonly GameSession session;

        public CashCardSelectionForm()
        {
            InitializeComponent();
            session = Game.Session;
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
            Close();
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Game.ExitShow();
        }
    }
}
