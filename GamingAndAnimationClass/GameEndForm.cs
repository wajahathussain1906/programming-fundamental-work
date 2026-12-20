using System;
using System.Drawing;
using System.Windows.Forms;
using GamingAndAnimationClass.Core;

namespace GamingAndAnimationClass
{
    /// <summary>
    /// Ending screen displayed when the player wins or loses the game.
    /// </summary>
    public partial class GameEndForm : Form
    {
        public GameEndForm(bool isVictory, int finalScore, DifficultyLevel difficulty)
        {
            InitializeComponent();

            if (isVictory)
            {
                lblResultTitle.Text = "YOU WON!";
                lblResultTitle.ForeColor = Color.LightGreen;
                lblResultMessage.Text = "All enemy ships have been destroyed!";
            }
            else
            {
                lblResultTitle.Text = "GAME OVER";
                lblResultTitle.ForeColor = Color.OrangeRed;
                lblResultMessage.Text = "Your ship was destroyed in battle.";
            }

            lblFinalScore.Text = "Final Score: " + finalScore;
            lblDifficultyPlayed.Text = "Difficulty: " + difficulty;
        }

        private void btnPlayAgain_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
