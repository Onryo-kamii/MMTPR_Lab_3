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
    public partial class Game : Form
    {
        public int WinPercent { get; set; }
        public int LosePercent { get; set; }
        public int RoundNum { get; set; }
        private int CurrentRount { get; set; }
        private int PlayerScore { get; set; }
        private int EnemyScore { get; set; }

        public Game()
        {
            InitializeComponent();
        }

        public Game(int winPercent, int roundNum) : this()
        {
            RoundNum = roundNum;
            WinPercent = winPercent;
            RoundsLabel.Text = "Game rounds: " + RoundNum.ToString();
            WinPercentLabel.Text = WinPercentLabel.Text + winPercent + "%";
            LosePercent = 100 - WinPercent;
            CurrentRount = 0;
            currentRoundLabel.Text = "Current round: " + (CurrentRount+1).ToString();
            player.BackColor = Color.Transparent;
            enemy.BackColor = Color.Transparent;
        }

        private void Game_Leave(object sender, EventArgs e)
        {
            Menu main = new Menu();
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            this.CurrentValue.Text = "Current Value: " + ProductPriceBar.Value;
        }

        private void NextRoundButton_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            int enemyPrice = random.Next(0, 1000);
            MessageBox.Show("Enemy has chosen the price of his product: " + enemyPrice);
            int playerPrice = ProductPriceBar.Value;
            if (playerPrice < enemyPrice)
            {
                PlayerScore = PlayerScore + playerPrice * WinPercent;
                EnemyScore = EnemyScore + enemyPrice * LosePercent;
            }
            else if (playerPrice > enemyPrice)
            {
                PlayerScore = PlayerScore + playerPrice * LosePercent;
                EnemyScore = EnemyScore + enemyPrice * WinPercent;
            }
            else if (playerPrice == enemyPrice)
            {
                PlayerScore = PlayerScore + playerPrice * 50;
                EnemyScore = EnemyScore + enemyPrice * 50;
            }
            ScoreLabel.Text = "Score: " + PlayerScore + " : " + EnemyScore;
            CurrentRount++;
            if (CurrentRount == RoundNum)
            {
                Result result = new Result(PlayerScore, EnemyScore);
                result.Show();
                this.Hide();
            }
            currentRoundLabel.Text = "Current Round: " + CurrentRount.ToString();
        }
    }
}
