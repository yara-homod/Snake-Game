using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Snake
{
    public partial class GameOverForm : Form
    {
        public GameOverForm(int score, int round)
        {
            InitializeComponent();

            lablScore.Text = "Your Score: " + score;
            lblRound.Text = "Round: " + round;
        }

        private void btnPlayAgain_Click(object sender, EventArgs e)
        {
            StartMenu Star = new StartMenu();
            Star.Show();
            this.Close();
        }

        private void btnBackToMenu_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}