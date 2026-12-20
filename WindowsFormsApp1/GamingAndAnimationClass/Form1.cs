using System;
using System.Windows.Forms;
using GamingAndAnimationClass.Core;

namespace GamingAndAnimationClass
{
    /// <summary>
    /// Main gameplay window hosting the game loop timer, HUD, and active Game instance.
    /// </summary>
    public partial class Form1 : Form
    {
        private readonly DifficultyLevel difficulty;
        private Game game;

        public bool ReturnToMainMenu { get; private set; }

        public Form1() : this(DifficultyLevel.Easy)
        {
        }

        public Form1(DifficultyLevel selectedDifficulty)
        {
            InitializeComponent();
            difficulty = selectedDifficulty;
            ReturnToMainMenu = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StartNewGame();
        }

        private void StartNewGame()
        {
            if (game != null)
            {
                game.ClearAllObjects(this.Controls);
            }

            game = new Game(difficulty);
            game.Initialize(this.Controls, this.ClientSize.Width, this.ClientSize.Height);

            lblDifficulty.Text = "Difficulty: " + difficulty;
            UpdateHud();
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (game == null || game.IsGameOver) return;

            game.Update(this.Controls, this.ClientSize.Width, this.ClientSize.Height);
            UpdateHud();

            if (game.IsGameOver)
            {
                timer1.Stop();
                ShowEndScreen();
            }
        }

        private void UpdateHud()
        {
            lblScore.Text = "Score: " + game.Score;
            lblEnemies.Text = "Enemies: " + game.Enemies.Count;
            lblHealth.Text = "Health: " + (game.Player != null ? game.Player.Health : 0);
        }

        private void ShowEndScreen()
        {
            using (GameEndForm endForm = new GameEndForm(game.IsVictory, game.Score, difficulty))
            {
                DialogResult result = endForm.ShowDialog(this);

                if (result == DialogResult.Retry)
                {
                    StartNewGame();
                }
                else if (result == DialogResult.OK)
                {
                    ReturnToMainMenu = true;
                    this.Close();
                }
                else
                {
                    ReturnToMainMenu = false;
                    this.Close();
                }
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                timer1.Stop();
                ReturnToMainMenu = true;
                this.Close();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
            if (game != null)
            {
                game.ClearAllObjects(this.Controls);
            }
        }
    }
}
