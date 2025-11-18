using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab4
{
    public partial class Result : Form
    {
        public int PlayerScore { get; set; }
        public int EnemyScore { get; set; }

        public Result()
        {
            InitializeComponent();
        }

        public Result(int playerScore, int enemyScore) : this()
        {
            PlayerScore = playerScore;
            EnemyScore = enemyScore;
            playerScoreLabel.Text = "Your score: " + PlayerScore.ToString();
            EnemyScoreLabel.Text = "Enemy score: " + EnemyScore.ToString();
            if (PlayerScore < EnemyScore)
            {
                WinnerLabel.Text = "You lost";
            }
            else if (PlayerScore > EnemyScore)
            {
                WinnerLabel.Text = "You are the winner!";
                pictureBox2.Hide();
            }
            else
            {
                WinnerLabel.Text = "Honest draw. Try again :)";
            }
        }
    }
}
