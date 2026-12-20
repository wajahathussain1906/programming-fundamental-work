namespace GamingAndAnimationClass
{
    partial class MainMenuForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pbPlayerPreview = new System.Windows.Forms.PictureBox();
            this.pbEnemyPreview1 = new System.Windows.Forms.PictureBox();
            this.pbEnemyPreview2 = new System.Windows.Forms.PictureBox();
            this.lblChooseDifficulty = new System.Windows.Forms.Label();
            this.btnEasy = new System.Windows.Forms.Button();
            this.btnMedium = new System.Windows.Forms.Button();
            this.btnHard = new System.Windows.Forms.Button();
            this.lblDifficultyInfo = new System.Windows.Forms.Label();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblControls = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbPlayerPreview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbEnemyPreview1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbEnemyPreview2)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 34F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lblTitle.Location = new System.Drawing.Point(100, 35);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(600, 65);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "SPACE SHOOTER";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.lblSubtitle.ForeColor = System.Drawing.Color.LightGray;
            this.lblSubtitle.Location = new System.Drawing.Point(150, 100);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(500, 28);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "OOP WinForms Arcade Edition";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbPlayerPreview
            // 
            this.pbPlayerPreview.BackColor = System.Drawing.Color.Transparent;
            this.pbPlayerPreview.Image = global::GamingAndAnimationClass.Properties.Resources.playerShip;
            this.pbPlayerPreview.Location = new System.Drawing.Point(362, 145);
            this.pbPlayerPreview.Name = "pbPlayerPreview";
            this.pbPlayerPreview.Size = new System.Drawing.Size(76, 60);
            this.pbPlayerPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbPlayerPreview.TabIndex = 2;
            this.pbPlayerPreview.TabStop = false;
            // 
            // pbEnemyPreview1
            // 
            this.pbEnemyPreview1.BackColor = System.Drawing.Color.Transparent;
            this.pbEnemyPreview1.Image = global::GamingAndAnimationClass.Properties.Resources.enemyGreen;
            this.pbEnemyPreview1.Location = new System.Drawing.Point(250, 150);
            this.pbEnemyPreview1.Name = "pbEnemyPreview1";
            this.pbEnemyPreview1.Size = new System.Drawing.Size(60, 50);
            this.pbEnemyPreview1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbEnemyPreview1.TabIndex = 3;
            this.pbEnemyPreview1.TabStop = false;
            // 
            // pbEnemyPreview2
            // 
            this.pbEnemyPreview2.BackColor = System.Drawing.Color.Transparent;
            this.pbEnemyPreview2.Image = global::GamingAndAnimationClass.Properties.Resources.enemyRed;
            this.pbEnemyPreview2.Location = new System.Drawing.Point(490, 150);
            this.pbEnemyPreview2.Name = "pbEnemyPreview2";
            this.pbEnemyPreview2.Size = new System.Drawing.Size(60, 50);
            this.pbEnemyPreview2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbEnemyPreview2.TabIndex = 4;
            this.pbEnemyPreview2.TabStop = false;
            // 
            // lblChooseDifficulty
            // 
            this.lblChooseDifficulty.BackColor = System.Drawing.Color.Transparent;
            this.lblChooseDifficulty.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblChooseDifficulty.ForeColor = System.Drawing.Color.White;
            this.lblChooseDifficulty.Location = new System.Drawing.Point(200, 228);
            this.lblChooseDifficulty.Name = "lblChooseDifficulty";
            this.lblChooseDifficulty.Size = new System.Drawing.Size(400, 30);
            this.lblChooseDifficulty.TabIndex = 5;
            this.lblChooseDifficulty.Text = "Select Difficulty";
            this.lblChooseDifficulty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnEasy
            // 
            this.btnEasy.BackColor = System.Drawing.Color.FromArgb(30, 45, 70);
            this.btnEasy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEasy.FlatAppearance.BorderSize = 2;
            this.btnEasy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEasy.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnEasy.ForeColor = System.Drawing.Color.White;
            this.btnEasy.Location = new System.Drawing.Point(165, 270);
            this.btnEasy.Name = "btnEasy";
            this.btnEasy.Size = new System.Drawing.Size(140, 48);
            this.btnEasy.TabIndex = 6;
            this.btnEasy.Text = "Easy";
            this.btnEasy.UseVisualStyleBackColor = false;
            this.btnEasy.Click += new System.EventHandler(this.btnEasy_Click);
            // 
            // btnMedium
            // 
            this.btnMedium.BackColor = System.Drawing.Color.FromArgb(30, 45, 70);
            this.btnMedium.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMedium.FlatAppearance.BorderSize = 2;
            this.btnMedium.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMedium.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnMedium.ForeColor = System.Drawing.Color.White;
            this.btnMedium.Location = new System.Drawing.Point(330, 270);
            this.btnMedium.Name = "btnMedium";
            this.btnMedium.Size = new System.Drawing.Size(140, 48);
            this.btnMedium.TabIndex = 7;
            this.btnMedium.Text = "Medium";
            this.btnMedium.UseVisualStyleBackColor = false;
            this.btnMedium.Click += new System.EventHandler(this.btnMedium_Click);
            // 
            // btnHard
            // 
            this.btnHard.BackColor = System.Drawing.Color.FromArgb(30, 45, 70);
            this.btnHard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHard.FlatAppearance.BorderSize = 2;
            this.btnHard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHard.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnHard.ForeColor = System.Drawing.Color.White;
            this.btnHard.Location = new System.Drawing.Point(495, 270);
            this.btnHard.Name = "btnHard";
            this.btnHard.Size = new System.Drawing.Size(140, 48);
            this.btnHard.TabIndex = 8;
            this.btnHard.Text = "Hard";
            this.btnHard.UseVisualStyleBackColor = false;
            this.btnHard.Click += new System.EventHandler(this.btnHard_Click);
            // 
            // lblDifficultyInfo
            // 
            this.lblDifficultyInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblDifficultyInfo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Italic);
            this.lblDifficultyInfo.ForeColor = System.Drawing.Color.LightSkyBlue;
            this.lblDifficultyInfo.Location = new System.Drawing.Point(120, 332);
            this.lblDifficultyInfo.Name = "lblDifficultyInfo";
            this.lblDifficultyInfo.Size = new System.Drawing.Size(560, 28);
            this.lblDifficultyInfo.TabIndex = 9;
            this.lblDifficultyInfo.Text = "Easy: 3 Enemies | Slow Speed | Relaxed Fire";
            this.lblDifficultyInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.FlatAppearance.BorderColor = System.Drawing.Color.Cyan;
            this.btnStart.FlatAppearance.BorderSize = 2;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnStart.ForeColor = System.Drawing.Color.White;
            this.btnStart.Location = new System.Drawing.Point(280, 382);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(240, 54);
            this.btnStart.TabIndex = 10;
            this.btnStart.Text = "START GAME";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(45, 45, 60);
            this.btnExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnExit.FlatAppearance.BorderSize = 1;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(330, 452);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(140, 40);
            this.btnExit.TabIndex = 11;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblControls
            // 
            this.lblControls.BackColor = System.Drawing.Color.Transparent;
            this.lblControls.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblControls.ForeColor = System.Drawing.Color.Silver;
            this.lblControls.Location = new System.Drawing.Point(80, 515);
            this.lblControls.Name = "lblControls";
            this.lblControls.Size = new System.Drawing.Size(640, 26);
            this.lblControls.TabIndex = 12;
            this.lblControls.Text = "Controls: Left / Right Arrow (or A / D) to Move   |   Spacebar to Shoot   |   Esc to Menu";
            this.lblControls.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MainMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.BackgroundImage = global::GamingAndAnimationClass.Properties.Resources.spaceStars;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Tile;
            this.ClientSize = new System.Drawing.Size(800, 560);
            this.Controls.Add(this.lblControls);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.lblDifficultyInfo);
            this.Controls.Add(this.btnHard);
            this.Controls.Add(this.btnMedium);
            this.Controls.Add(this.btnEasy);
            this.Controls.Add(this.lblChooseDifficulty);
            this.Controls.Add(this.pbEnemyPreview2);
            this.Controls.Add(this.pbEnemyPreview1);
            this.Controls.Add(this.pbPlayerPreview);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Space Shooter - Main Menu";
            ((System.ComponentModel.ISupportInitialize)(this.pbPlayerPreview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbEnemyPreview1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbEnemyPreview2)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.PictureBox pbPlayerPreview;
        private System.Windows.Forms.PictureBox pbEnemyPreview1;
        private System.Windows.Forms.PictureBox pbEnemyPreview2;
        private System.Windows.Forms.Label lblChooseDifficulty;
        private System.Windows.Forms.Button btnEasy;
        private System.Windows.Forms.Button btnMedium;
        private System.Windows.Forms.Button btnHard;
        private System.Windows.Forms.Label lblDifficultyInfo;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblControls;
    }
}
