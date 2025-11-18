namespace Lab4
{
    partial class Game
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Game));
            this.RoundsLabel = new System.Windows.Forms.Label();
            this.WinPercentLabel = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.ScoreLabel = new System.Windows.Forms.Label();
            this.currentRoundLabel = new System.Windows.Forms.Label();
            this.player = new System.Windows.Forms.PictureBox();
            this.enemy = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ProductPriceBar = new System.Windows.Forms.TrackBar();
            this.CurrentValue = new System.Windows.Forms.Label();
            this.NextRoundButton = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.player)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductPriceBar)).BeginInit();
            this.SuspendLayout();
            // 
            // RoundsLabel
            // 
            this.RoundsLabel.AutoSize = true;
            this.RoundsLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RoundsLabel.Location = new System.Drawing.Point(3, 11);
            this.RoundsLabel.Name = "RoundsLabel";
            this.RoundsLabel.Size = new System.Drawing.Size(120, 18);
            this.RoundsLabel.TabIndex = 0;
            this.RoundsLabel.Text = "Game rounds: ";
            // 
            // WinPercentLabel
            // 
            this.WinPercentLabel.AutoSize = true;
            this.WinPercentLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.WinPercentLabel.Location = new System.Drawing.Point(185, 11);
            this.WinPercentLabel.Name = "WinPercentLabel";
            this.WinPercentLabel.Size = new System.Drawing.Size(161, 18);
            this.WinPercentLabel.TabIndex = 1;
            this.WinPercentLabel.Text = "Winner Percentage: ";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.ScoreLabel);
            this.panel1.Controls.Add(this.currentRoundLabel);
            this.panel1.Controls.Add(this.RoundsLabel);
            this.panel1.Controls.Add(this.WinPercentLabel);
            this.panel1.Location = new System.Drawing.Point(6, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(925, 41);
            this.panel1.TabIndex = 2;
            // 
            // ScoreLabel
            // 
            this.ScoreLabel.AutoSize = true;
            this.ScoreLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ScoreLabel.ForeColor = System.Drawing.Color.Red;
            this.ScoreLabel.Location = new System.Drawing.Point(639, 11);
            this.ScoreLabel.Name = "ScoreLabel";
            this.ScoreLabel.Size = new System.Drawing.Size(70, 20);
            this.ScoreLabel.TabIndex = 3;
            this.ScoreLabel.Text = "Score: ";
            // 
            // currentRoundLabel
            // 
            this.currentRoundLabel.AutoSize = true;
            this.currentRoundLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.currentRoundLabel.Location = new System.Drawing.Point(415, 11);
            this.currentRoundLabel.Name = "currentRoundLabel";
            this.currentRoundLabel.Size = new System.Drawing.Size(128, 18);
            this.currentRoundLabel.TabIndex = 2;
            this.currentRoundLabel.Text = "Current Round: ";
            // 
            // player
            // 
            this.player.Image = ((System.Drawing.Image)(resources.GetObject("player.Image")));
            this.player.Location = new System.Drawing.Point(84, 179);
            this.player.Name = "player";
            this.player.Size = new System.Drawing.Size(143, 219);
            this.player.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.player.TabIndex = 3;
            this.player.TabStop = false;
            // 
            // enemy
            // 
            this.enemy.Image = ((System.Drawing.Image)(resources.GetObject("enemy.Image")));
            this.enemy.Location = new System.Drawing.Point(605, 179);
            this.enemy.Name = "enemy";
            this.enemy.Size = new System.Drawing.Size(143, 219);
            this.enemy.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.enemy.TabIndex = 4;
            this.enemy.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(309, 98);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(198, 22);
            this.label1.TabIndex = 5;
            this.label1.Text = "Select You Product Price";
            // 
            // ProductPriceBar
            // 
            this.ProductPriceBar.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ProductPriceBar.Location = new System.Drawing.Point(291, 179);
            this.ProductPriceBar.Maximum = 1000;
            this.ProductPriceBar.Name = "ProductPriceBar";
            this.ProductPriceBar.Size = new System.Drawing.Size(230, 56);
            this.ProductPriceBar.TabIndex = 6;
            this.ProductPriceBar.Scroll += new System.EventHandler(this.trackBar1_Scroll);
            // 
            // CurrentValue
            // 
            this.CurrentValue.AutoSize = true;
            this.CurrentValue.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.CurrentValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.CurrentValue.Location = new System.Drawing.Point(359, 141);
            this.CurrentValue.Name = "CurrentValue";
            this.CurrentValue.Size = new System.Drawing.Size(102, 18);
            this.CurrentValue.TabIndex = 7;
            this.CurrentValue.Text = "Current Value: 0";
            // 
            // NextRoundButton
            // 
            this.NextRoundButton.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.NextRoundButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.NextRoundButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NextRoundButton.Location = new System.Drawing.Point(313, 314);
            this.NextRoundButton.Name = "NextRoundButton";
            this.NextRoundButton.Size = new System.Drawing.Size(168, 65);
            this.NextRoundButton.TabIndex = 8;
            this.NextRoundButton.Text = "Set Price!";
            this.NextRoundButton.UseVisualStyleBackColor = false;
            this.NextRoundButton.Click += new System.EventHandler(this.NextRoundButton_Click);
            // 
            // Game
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(932, 427);
            this.Controls.Add(this.NextRoundButton);
            this.Controls.Add(this.CurrentValue);
            this.Controls.Add(this.ProductPriceBar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.enemy);
            this.Controls.Add(this.player);
            this.Controls.Add(this.panel1);
            this.Name = "Game";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Game";
            this.Leave += new System.EventHandler(this.Game_Leave);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.player)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductPriceBar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label RoundsLabel;
        private System.Windows.Forms.Label WinPercentLabel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label currentRoundLabel;
        private System.Windows.Forms.Label ScoreLabel;
        private System.Windows.Forms.PictureBox player;
        private System.Windows.Forms.PictureBox enemy;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TrackBar ProductPriceBar;
        private System.Windows.Forms.Label CurrentValue;
        private System.Windows.Forms.Button NextRoundButton;
    }
}