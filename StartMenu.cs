using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Snake
{
    public partial class StartMenu : Form
    {
        public StartMenu()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;   
            this.BackColor = Color.White;

            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) this.Close(); };

            LoadHighScore();
        }

        private void LoadHighScore()
        {
            int high = 0;
            if (File.Exists("score.txt"))
                int.TryParse(File.ReadAllText("score.txt"), out high);

            if (Controls.ContainsKey("lblHigh"))
            {
                var lblHigh = (Label)Controls["lblHigh"];
                lblHigh.Text = "High Score: " + high;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Snake game = new Snake();
            game.FormClosed += (s, args) => { this.Show(); LoadHighScore(); };

            this.Hide();
            game.Show();
        }
    }
}
