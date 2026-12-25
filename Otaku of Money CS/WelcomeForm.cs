using System;
using System.Windows.Forms;

namespace OtakuOfMoney
{
    public partial class WelcomeForm : GameForm
    {
        public WelcomeForm()
        {
            InitializeComponent();
            PictureBox1.Image = GameResources.Logo;
        }

        /// <summary>Loads the game data, then opens the Enter Host screen and the Player Screen.</summary>
        private void StartRegularGame()
        {
            GameData data = GameDataLoader.Prompt(this);
            if (data == null) return;
            Game.Data = data;

            // open the enter host
            new EnterHostForm().Show();

            // show the Player Screen with the logo
            Game.Viewer.ShowLogoView();

            Close();
        }

        /// <summary>Loads the game data, then goes straight to the cash card selection.</summary>
        private void StartAudienceGame()
        {
            GameData data = GameDataLoader.Prompt(this);
            if (data == null) return;
            Game.Data = data;
            Game.NewSession();

            // open cash card selection
            new CashCardSelectionForm().Show();

            Close();
        }

        private void OpeningScreen_Click(object sender, EventArgs e)
        {
            StartRegularGame();
        }

        private void Audience_Click(object sender, EventArgs e)
        {
            StartAudienceGame();
        }

        private void RegularGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StartRegularGame();
        }

        private void AudienceGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StartAudienceGame();
        }

        private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var about = new AboutBox())
            {
                about.ShowDialog(this);
            }
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            // end the program
            Game.ExitShow();
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // end the program
            Game.ExitShow();
        }
    }
}
