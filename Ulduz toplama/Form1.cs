namespace Ulduz_toplama
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Random r= new Random();
        int score = 0;
        int timeLeft = 30;
        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Interval = 800;  
            timer2.Interval = 1000; 
            pictureBox.Visible = false;
        }
        private void button_Click(object sender, EventArgs e)
        {
            score = 0;
            timeLeft = 30;
            label1.Text = "Xal: " + score;
            label2.Text = "Vaxt: " + timeLeft;
            button.Enabled = false;
            pictureBox.Visible = true;
            MoveStarRandomly();
            timer1.Start();
            timer2.Start();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            MoveStarRandomly();
        }
        private void pictureBox_Click(object sender, EventArgs e)
        {
            if (!pictureBox.Visible) return;
            score++;
            label1.Text = "Xal: " + score;
            MoveStarRandomly();
            timer1.Stop();
            timer1.Start();
        }
        private void timer2_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            label2.Text = "Vaxt: " + timeLeft;
            if (timeLeft <= 0)
            {
                timer2.Stop();
                timer1.Stop();
                pictureBox.Visible = false;
                button.Enabled = true;
                MessageBox.Show("Oyun bitdi!\nYekun xalınız: " + score, "Nəticə", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void MoveStarRandomly()
        {
            int topSafeMargin = 65;
            int maxX = Math.Max(0, this.ClientSize.Width - pictureBox.Width);
            int maxY = Math.Max(topSafeMargin, this.ClientSize.Height - pictureBox.Height);
            int newX = r.Next(0, maxX + 1);
            int newY = r.Next(topSafeMargin, maxY + 1);
            pictureBox.Location = new Point(newX, newY);
        }
    }
}