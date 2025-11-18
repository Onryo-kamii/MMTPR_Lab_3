namespace Lab4
{
    partial class Menu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            this.StartGame = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.selectedPercents = new System.Windows.Forms.Label();
            this.WinPercent = new System.Windows.Forms.TrackBar();
            this.label2 = new System.Windows.Forms.Label();
            this.RoundNum = new System.Windows.Forms.NumericUpDown();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.WinPercent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RoundNum)).BeginInit();
            this.SuspendLayout();
            // 
            // StartGame
            // 
            this.StartGame.BackColor = System.Drawing.Color.Plum;
            this.StartGame.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StartGame.Location = new System.Drawing.Point(204, 307);
            this.StartGame.Name = "StartGame";
            this.StartGame.Size = new System.Drawing.Size(193, 56);
            this.StartGame.TabIndex = 0;
            this.StartGame.Text = "Start Game";
            this.StartGame.UseVisualStyleBackColor = false;
            this.StartGame.Click += new System.EventHandler(this.StartGame_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(214, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(183, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "Number of rounds";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.selectedPercents);
            this.panel1.Controls.Add(this.WinPercent);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.RoundNum);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.StartGame);
            this.panel1.Location = new System.Drawing.Point(100, 21);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(613, 402);
            this.panel1.TabIndex = 3;
            // 
            // selectedPercents
            // 
            this.selectedPercents.AutoSize = true;
            this.selectedPercents.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectedPercents.Location = new System.Drawing.Point(189, 255);
            this.selectedPercents.Name = "selectedPercents";
            this.selectedPercents.Size = new System.Drawing.Size(224, 22);
            this.selectedPercents.TabIndex = 6;
            this.selectedPercents.Text = "Selected Percents: 50%";
            // 
            // WinPercent
            // 
            this.WinPercent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.WinPercent.Location = new System.Drawing.Point(193, 196);
            this.WinPercent.Maximum = 100;
            this.WinPercent.Minimum = 50;
            this.WinPercent.Name = "WinPercent";
            this.WinPercent.Size = new System.Drawing.Size(219, 56);
            this.WinPercent.TabIndex = 5;
            this.WinPercent.Value = 50;
            this.WinPercent.Scroll += new System.EventHandler(this.WinPercent_Scroll);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(206, 153);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(191, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Percentage for win";
            // 
            // RoundNum
            // 
            this.RoundNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RoundNum.Location = new System.Drawing.Point(252, 84);
            this.RoundNum.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.RoundNum.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.RoundNum.Name = "RoundNum";
            this.RoundNum.Size = new System.Drawing.Size(87, 27);
            this.RoundNum.TabIndex = 3;
            this.RoundNum.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.Name = "Menu";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.WinPercent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RoundNum)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button StartGame;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.NumericUpDown RoundNum;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TrackBar WinPercent;
        private System.Windows.Forms.Label selectedPercents;
    }
}

