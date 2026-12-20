using System;
using System.Drawing;
using System.Windows.Forms;
using GamingAndAnimationClass.Core;

namespace GamingAndAnimationClass
{
    /// <summary>
    /// Main Menu screen allowing the player to choose a difficulty level and start the game.
    /// </summary>
    public partial class MainMenuForm : Form
    {
        private DifficultyLevel selectedDifficulty = DifficultyLevel.Easy;

        public MainMenuForm()
        {
            InitializeComponent();
            UpdateDifficultySelectionUI();
        }

        private void btnEasy_Click(object sender, EventArgs e)
        {
            selectedDifficulty = DifficultyLevel.Easy;
            UpdateDifficultySelectionUI();
        }

        private void btnMedium_Click(object sender, EventArgs e)
        {
            selectedDifficulty = DifficultyLevel.Medium;
            UpdateDifficultySelectionUI();
        }

        private void btnHard_Click(object sender, EventArgs e)
        {
            selectedDifficulty = DifficultyLevel.Hard;
            UpdateDifficultySelectionUI();
        }

        private void UpdateDifficultySelectionUI()
        {
            btnEasy.BackColor = Color.FromArgb(30, 45, 70);
            btnMedium.BackColor = Color.FromArgb(30, 45, 70);
            btnHard.BackColor = Color.FromArgb(30, 45, 70);

            btnEasy.FlatAppearance.BorderColor = Color.DimGray;
            btnMedium.FlatAppearance.BorderColor = Color.DimGray;
            btnHard.FlatAppearance.BorderColor = Color.DimGray;

            switch (selectedDifficulty)
            {
                case DifficultyLevel.Easy:
                    btnEasy.BackColor = Color.FromArgb(24, 120, 72);
                    btnEasy.FlatAppearance.BorderColor = Color.LightGreen;
                    lblDifficultyInfo.Text = "Easy: 3 Enemies | Slow Speed | Relaxed Fire";
                    break;
                case DifficultyLevel.Medium:
                    btnMedium.BackColor = Color.FromArgb(180, 115, 20);
                    btnMedium.FlatAppearance.BorderColor = Color.Gold;
                    lblDifficultyInfo.Text = "Medium: 5 Enemies | Moderate Speed | 2-Hit Enemies";
                    break;
                case DifficultyLevel.Hard:
                    btnHard.BackColor = Color.FromArgb(165, 35, 45);
                    btnHard.FlatAppearance.BorderColor = Color.Salmon;
                    lblDifficultyInfo.Text = "Hard: 7 Enemies | Fast Speed | 3-Hit Enemies";
                    break;
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (Form1 gameForm = new Form1(selectedDifficulty))
            {
                gameForm.ShowDialog();

                if (gameForm.ReturnToMainMenu)
                {
                    this.Show();
                }
                else
                {
                    this.Close();
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
