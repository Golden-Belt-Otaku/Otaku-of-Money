using System;
using System.Windows.Forms;

namespace OtakuOfMoney
{
    public partial class EnterHostForm : GameForm
    {
        public EnterHostForm()
        {
            InitializeComponent();
            PictureBox1.Image = GameResources.Logo;
            Game.AddViewerMenu(TopMenu);
        }

        private void EnterHostForm_Load(object sender, EventArgs e)
        {
            // show the Player Screen with the logo
            Game.Viewer.ShowLogoView();
        }

        private void Opening_Click(object sender, EventArgs e)
        {
            // perform opening theme
            GameResources.PlayTheme();
        }

        private void StopTheme_Click(object sender, EventArgs e)
        {
            GameResources.StopTheme();
        }

        private void GameStart_Click(object sender, EventArgs e)
        {
            GameResources.StopTheme();

            // a new contestant: new machine amounts and new cash cards
            Game.NewSession();

            // open cash card selection (it takes the logo off the Player Screen)
            new CashCardSelectionForm().Show();

            Close();
        }

        private void LoadData_Click(object sender, EventArgs e)
        {
            // new cash machine names and questions for the next contestant
            GameData data = GameDataLoader.Prompt(this);
            if (data != null)
            {
                Game.Data = data;
            }
        }

        private void EndShow_Click(object sender, EventArgs e)
        {
            // end the show
            Game.ExitShow();
        }

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // end the show
            Game.ExitShow();
        }
    }
}
