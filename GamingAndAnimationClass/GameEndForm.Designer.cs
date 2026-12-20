namespace GamingAndAnimationClass
{
    partial class GameEndForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblResultTitle = new System.Windows.Forms.Label();
            this.lblResultMessage = new System.Windows.Forms.Label();
            this.lblFinalScore = new System.Windows.Forms.Label();
            this.lblDifficultyPlayed = new System.Windows.Forms.Label();
            this.pbBadge = new System.Windows.Forms.PictureBox();
            this.btnPlayAgain = new System.Windows.Forms.Button();
            this.btnMainMenu = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbBadge)).BeginInit();
            this.SuspendLayout();
            // 
            // lblResultTitle
            // 
            this.lblResultTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblResultTitle.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblResultTitle.ForeColor = System.Drawing.Color.LightGreen;
            this.lblResultTitle.Location = new System.Drawing.Point(40, 28);
            this.lblResultTitle.Name = "lblResultTitle";
            this.lblResultTitle.Size = new System.Drawing.Size(400, 55);
            this.lblResultTitle.TabIndex = 0;
            this.lblResultTitle.Text = "YOU WON!";
            this.lblResultTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblResultMessage
            // 
            this.lblResultMessage.BackColor = System.Drawing.Color.Transparent;
            this.lblResultMessage.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblResultMessage.ForeColor = System.Drawing.Color.LightGray;
            this.lblResultMessage.Location = new System.Drawing.Point(40, 88);
            this.lblResultMessage.Name = "lblResultMessage";
            this.lblResultMessage.Size = new System.Drawing.Size(400, 28);
            this.lblResultMessage.TabIndex = 1;
            this.lblResultMessage.Text = "All enemy ships have been destroyed!";
            this.lblResultMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbBadge
            // 
            this.pbBadge.BackColor = System.Drawing.Color.Transparent;
            this.pbBadge.Image = global::GamingAndAnimationClass.Properties.Resources.playerShip;
            this.pbBadge.Location = new System.Drawing.Point(205, 128);
            this.pbBadge.Name = "pbBadge";
            this.pbBadge.Size = new System.Drawing.Size(70, 55);
            this.pbBadge.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbBadge.TabIndex = 2;
            this.pbBadge.TabStop = false;
            // 
            // lblFinalScore
            // 
            this.lblFinalScore.BackColor = System.Drawing.Color.Transparent;
            this.lblFinalScore.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblFinalScore.ForeColor = System.Drawing.Color.Gold;
            this.lblFinalScore.Location = new System.Drawing.Point(60, 198);
            this.lblFinalScore.Name = "lblFinalScore";
            this.lblFinalScore.Size = new System.Drawing.Size(360, 32);
            this.lblFinalScore.TabIndex = 3;
            this.lblFinalScore.Text = "Final Score: 0";
            this.lblFinalScore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDifficultyPlayed
            // 
            this.lblDifficultyPlayed.BackColor = System.Drawing.Color.Transparent;
            this.lblDifficultyPlayed.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblDifficultyPlayed.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lblDifficultyPlayed.Location = new System.Drawing.Point(60, 232);
            this.lblDifficultyPlayed.Name = "lblDifficultyPlayed";
            this.lblDifficultyPlayed.Size = new System.Drawing.Size(360, 28);
            this.lblDifficultyPlayed.TabIndex = 4;
            this.lblDifficultyPlayed.Text = "Difficulty: Easy";
            this.lblDifficultyPlayed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPlayAgain
            // 
            this.btnPlayAgain.BackColor = System.Drawing.Color.FromArgb(24, 130, 75);
            this.btnPlayAgain.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlayAgain.FlatAppearance.BorderColor = System.Drawing.Color.LightGreen;
            this.btnPlayAgain.FlatAppearance.BorderSize = 2;
            this.btnPlayAgain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlayAgain.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.btnPlayAgain.ForeColor = System.Drawing.Color.White;
            this.btnPlayAgain.Location = new System.Drawing.Point(130, 278);
            this.btnPlayAgain.Name = "btnPlayAgain";
            this.btnPlayAgain.Size = new System.Drawing.Size(220, 42);
            this.btnPlayAgain.TabIndex = 5;
            this.btnPlayAgain.Text = "Play Again";
            this.btnPlayAgain.UseVisualStyleBackColor = false;
            this.btnPlayAgain.Click += new System.EventHandler(this.btnPlayAgain_Click);
            // 
            // btnMainMenu
            // 
            this.btnMainMenu.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnMainMenu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMainMenu.FlatAppearance.BorderColor = System.Drawing.Color.Cyan;
            this.btnMainMenu.FlatAppearance.BorderSize = 2;
            this.btnMainMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMainMenu.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.btnMainMenu.ForeColor = System.Drawing.Color.White;
            this.btnMainMenu.Location = new System.Drawing.Point(130, 332);
            this.btnMainMenu.Name = "btnMainMenu";
            this.btnMainMenu.Size = new System.Drawing.Size(220, 42);
            this.btnMainMenu.TabIndex = 6;
            this.btnMainMenu.Text = "Main Menu";
            this.btnMainMenu.UseVisualStyleBackColor = false;
            this.btnMainMenu.Click += new System.EventHandler(this.btnMainMenu_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(145, 35, 45);
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderColor = System.Drawing.Color.Salmon;
            this.btnExit.FlatAppearance.BorderSize = 1;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(170, 386);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(140, 36);
            this.btnExit.TabIndex = 7;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // GameEndForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.BackgroundImage = global::GamingAndAnimationClass.Properties.Resources.spaceStars;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Tile;
            this.ClientSize = new System.Drawing.Size(480, 445);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnMainMenu);
            this.Controls.Add(this.btnPlayAgain);
            this.Controls.Add(this.lblDifficultyPlayed);
            this.Controls.Add(this.lblFinalScore);
            this.Controls.Add(this.pbBadge);
            this.Controls.Add(this.lblResultMessage);
            this.Controls.Add(this.lblResultTitle);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GameEndForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Space Shooter - Game Result";
            ((System.ComponentModel.ISupportInitialize)(this.pbBadge)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblResultTitle;
        private System.Windows.Forms.Label lblResultMessage;
        private System.Windows.Forms.Label lblFinalScore;
        private System.Windows.Forms.Label lblDifficultyPlayed;
        private System.Windows.Forms.PictureBox pbBadge;
        private System.Windows.Forms.Button btnPlayAgain;
        private System.Windows.Forms.Button btnMainMenu;
        private System.Windows.Forms.Button btnExit;
    }
}
