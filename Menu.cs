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
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void StartGame_Click(object sender, EventArgs e)
        {
            Game game = new Game(WinPercent.Value, (int)RoundNum.Value);
            game.Show();
        }

        private void WinPercent_Scroll(object sender, EventArgs e)
        {
            selectedPercents.Text = "Selected Percents: " + WinPercent.Value + "%";
        }
    }
}

