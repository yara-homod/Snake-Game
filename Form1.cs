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
    public partial class Snake : Form
    {
        int cols, rows, score = 0, dx = 0, dy = 0, front = 0, back = 0;

        const int Cell = 20;
        const int Max = 1250;
        int headerHeight = 72;   

        
        int round = 1; 
        int[] roundTarget = { 10, 20, 30 };  
        int[] roundSpeed = { 70, 55, 40 };   
        Color[] foodColors = { Color.Red, Color.Gold, Color.LimeGreen }; 
        int[] growPerFood = { 1, 2, 3 };    
        int growLeft = 0;

       
        Timer roundMessageTimer = new Timer();

        
        bool waitingForRoundStart = false;

        Piece[] snake = new Piece[Max];
        List<int> available = new List<int>();
        bool[,] visit;

        Random rand = new Random();
        Timer timer = new Timer();

        public Snake()
        {
            InitializeComponent();

            this.ClientSize = new Size(1000, 500);
            this.KeyPreview = true;
            this.KeyDown += Snake_KeyDown;

            
            SetupRoundMessageUI();
            roundMessageTimer.Interval = 1000; 
            roundMessageTimer.Tick += HideRoundMessage;

            
            round = 1;
            if (lblLevel != null) lblLevel.Text = "Round 1";

            intial();
            launchTimer();
        }

       
        private void ShowGameOver(string reason = "")
        {
            timer.Stop();

           
            GameOverForm over = new GameOverForm(score, round);

            over.FormClosed += (s, e) =>
            {
               
            };

            over.Show();
            this.Hide();
        }

        private void SetupRoundMessageUI()
        {
            if (this.Controls.ContainsKey("lblRoundMessage"))
            {
                var lbl = this.Controls["lblRoundMessage"] as Label;
                if (lbl != null)
                {
                    lbl.Visible = false;
                    lbl.Dock = DockStyle.Fill;
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    lbl.BackColor = Color.Transparent;
                    lbl.Font = new Font("Segoe UI", 42, FontStyle.Bold);
                    lbl.ForeColor = Color.Orange;
                    lbl.BringToFront();
                }
            }
            else
            {
                Label lblRoundMessage = new Label();
                lblRoundMessage.Name = "lblRoundMessage";
                lblRoundMessage.Text = "";
                lblRoundMessage.Visible = false;
                lblRoundMessage.Dock = DockStyle.Fill;
                lblRoundMessage.TextAlign = ContentAlignment.MiddleCenter;
                lblRoundMessage.BackColor = Color.Transparent;
                lblRoundMessage.Font = new Font("Segoe UI", 42, FontStyle.Bold);
                lblRoundMessage.ForeColor = Color.Orange;
                this.Controls.Add(lblRoundMessage);
                lblRoundMessage.BringToFront();
            }
        }

        private Label GetRoundMessageLabel()
        {
            return this.Controls["lblRoundMessage"] as Label;
        }

        private void ShowRoundMessage(string text, Color color)
        {
            var lbl = GetRoundMessageLabel();
            if (lbl == null) return;

            lbl.Text = text;
            lbl.ForeColor = color;
            lbl.Visible = true;
            lbl.BringToFront();

            roundMessageTimer.Stop();
            roundMessageTimer.Start();
        }

        private void HideRoundMessage(object sender, EventArgs e)
        {
            var lbl = GetRoundMessageLabel();
            if (lbl != null) lbl.Visible = false;

            roundMessageTimer.Stop();
        }

        private void PauseForNextRound()
        {
            timer.Stop();
            dx = 0; dy = 0;
            waitingForRoundStart = true;
        }

        private void launchTimer()
        {
            timer.Interval = roundSpeed[round - 1];
            timer.Tick += move;
            timer.Start();
        }

        private void Snake_KeyDown(object sender, KeyEventArgs e)
        {
          
            if (waitingForRoundStart)
            {
                switch (e.KeyCode)
                {
                    case Keys.Right: dx = Cell; dy = 0; break;
                    case Keys.Left: dx = -Cell; dy = 0; break;
                    case Keys.Up: dy = -Cell; dx = 0; break;
                    case Keys.Down: dy = Cell; dx = 0; break;
                    default: return;
                }

                waitingForRoundStart = false;
                timer.Start();
                return;
            }

            
            switch (e.KeyCode)
            {
                case Keys.Right:
                    if (dx != -Cell) { dx = Cell; dy = 0; }
                    break;

                case Keys.Left:
                    if (dx != Cell) { dx = -Cell; dy = 0; }
                    break;

                case Keys.Up:
                    if (dy != Cell) { dy = -Cell; dx = 0; }
                    break;

                case Keys.Down:
                    if (dy != -Cell) { dy = Cell; dx = 0; }
                    break;
            }
        }

        private void move(object sender, EventArgs e)
        {
            if (dx == 0 && dy == 0) return;

            int x = snake[front].Location.X;
            int y = snake[front].Location.Y;

            int nx = x + dx;
            int ny = y + dy;

            
            if (game_over(nx, ny))
            {
                ShowGameOver("Wall");
                return;
            }

            int gx = nx / Cell;
            int gy = (ny - headerHeight) / Cell;

            
            if (hits(gy, gx))
            {
                ShowGameOver("Body");
                return;
            }

            if (collisionFoodCell(gx, gy))
            {
                score++;
                lblScore.Text = "Score: " + score;

               
                growLeft += growPerFood[round - 1];

               
                Piece head = new Piece(nx, ny);
                front = (front - 1 + Max) % Max;
                snake[front] = head;

                visit[gy, gx] = true;
                Controls.Add(head);
                head.BringToFront();

                
                CheckRoundProgress();

                
                randomFood();
            }
            else
            {
                if (growLeft > 0)
                {
                    growLeft--;

                    Piece head = new Piece(nx, ny);
                    front = (front - 1 + Max) % Max;
                    snake[front] = head;

                    visit[gy, gx] = true;
                    Controls.Add(head);
                    head.BringToFront();
                }
                else
                {
                    int tailGX = snake[back].Location.X / Cell;
                    int tailGY = (snake[back].Location.Y - headerHeight) / Cell;
                    visit[tailGY, tailGX] = false;

                    front = (front - 1 + Max) % Max;
                    snake[front] = snake[back];
                    snake[front].Location = new Point(nx, ny);

                    back = (back - 1 + Max) % Max;

                    visit[gy, gx] = true;
                }
            }

            lblFood.BringToFront();
        }

        private void CheckRoundProgress()
        {
            if (round == 1 && score == roundTarget[0])
            {
                round = 2;
                if (lblLevel != null) lblLevel.Text = "Round 2";
                timer.Interval = roundSpeed[1];

                lblFood.BackColor = foodColors[1];
                lblFood.Invalidate();

                ShowRoundMessage("ROUND 2", Color.FromArgb(255, 140, 0));
                PauseForNextRound();
            }
            else if (round == 2 && score == roundTarget[1])
            {
                round = 3;
                if (lblLevel != null) lblLevel.Text = "Round 3";
                timer.Interval = roundSpeed[2];

                lblFood.BackColor = foodColors[2];
                lblFood.Invalidate();

                ShowRoundMessage("ROUND 3", Color.FromArgb(0, 200, 120));
                PauseForNextRound();
            }
            else if (round == 3 && score == roundTarget[2])
            {
                timer.Stop();
                MessageBox.Show("You Win!");
            }
        }

        private void randomFood()
        {
            available.Clear();

            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    if (!visit[r, c])
                        available.Add(r * cols + c);

            if (available.Count == 0)
            {
                timer.Stop();
                MessageBox.Show("You Win!");
                return;
            }

            int idx = rand.Next(available.Count);
            int pos = available[idx];

            int rr = pos / cols;
            int cc = pos % cols;

            lblFood.Location = new Point(cc * Cell, headerHeight + rr * Cell);

            lblFood.BackColor = foodColors[round - 1];
            lblFood.BringToFront();
        }

        private bool hits(int r, int c)
        {
            if (r < 0 || c < 0 || r >= rows || c >= cols) return true;

            if (visit[r, c])
            {
                return true;
            }
            return false;
        }

        private bool collisionFoodCell(int gx, int gy)
        {
            int foodGX = lblFood.Location.X / Cell;
            int foodGY = (lblFood.Location.Y - headerHeight) / Cell;
            return gx == foodGX && gy == foodGY;
        }

        private bool game_over(int x, int y)
        {
            return x < 0 ||
                   y < headerHeight ||
                   x >= cols * Cell ||
                   y >= headerHeight + rows * Cell;
        }

        private void intial()
        {
            cols = this.ClientSize.Width / Cell;
            rows = (this.ClientSize.Height - headerHeight) / Cell;

            visit = new bool[rows, cols];
            available.Clear();

            lblFood.AutoSize = false;
            lblFood.Size = new Size(Cell, Cell);
            lblFood.Text = "";
            lblFood.Visible = true;
            lblFood.BackColor = foodColors[round - 1];

            if (!Controls.Contains(lblFood))
                Controls.Add(lblFood);

            lblFood.BringToFront();

            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    visit[r, c] = false;

            score = 0;
            lblScore.Text = "Score: 0";
            growLeft = 0;

            int startX = rand.Next(cols) * Cell;
            int startY = headerHeight + (rand.Next(rows) * Cell);

            Piece head = new Piece(startX, startY);

            front = 0;
            back = 0;
            snake[front] = head;

            visit[(startY - headerHeight) / Cell, startX / Cell] = true;

            Controls.Add(head);
            head.BringToFront();

            randomFood();
        }
    }
}