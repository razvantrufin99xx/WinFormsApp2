namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public Graphics g;
        public Pen p = new Pen(Color.Black);
        public Brush b = new SolidBrush(Color.Black);
        public Font f;
        public bool ismousedown = false;
        private void Form1_Load(object sender, EventArgs e)
        {
            this.g = this.CreateGraphics();
            this.f = this.Font;

        }

        public void drawLines(int x, int y)
        {
            g.DrawLine(p, new Point(100 - x, 100 - y), new Point(250 + x, 250 + y));
            g.DrawLine(p, new Point(100 + x, 100 - y), new Point(250 + x, 250 + y));

            g.DrawLine(p, new Point(100 - x, 100 + y), new Point(250 + x, 250 + y));
            g.DrawLine(p, new Point(100 + x, 100 + y), new Point(250 + x, 250 + y));

            g.DrawLine(p, new Point(100 - x, 100 - y), new Point(250 - x, 250 - y));
            g.DrawLine(p, new Point(100 + x, 100 - y), new Point(250 - x, 250 - y));

            g.DrawLine(p, new Point(100 - x, 100 + y), new Point(250 - x, 250 - y));
            g.DrawLine(p, new Point(100 + x, 100 + y), new Point(250 - x, 250 - y));
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (ismousedown == false)
            {
                g.Clear(this.BackColor);
                drawLines(e.X, e.Y);
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            ismousedown = true;
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            ismousedown = false;
        }
    }
}
