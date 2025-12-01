namespace Sube2.HelloWindowsApp
{
    public partial class Form1 : Form
    {
        int toplam = 0;

        public Form1()
        {
            InitializeComponent();
            var btn = new Button();
            btn.Text = "Bizim Button";
            btn.Size = new Size(100, 50);
            btn.Location = new Point(100, 100);
            btn.Click += button1_Click;
            this.Controls.Add(btn);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(textBox1.Text);
        }

        private void btn_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            toplam += int.Parse(btn.Text);
        }

        //private void button3_Click(object sender, EventArgs e)
        //{
        //    Toplam(btn2);
        //}

        //private void button4_Click(object sender, EventArgs e)
        //{
        //    Toplam(btn3);
        //}

        //void Toplam(Button btn)
        //{
        //    toplam += int.Parse(btn.Text);
        //}
        private void button5_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Toplam:{toplam}");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Test");
        }

        private void button7_MouseMove(object sender, MouseEventArgs e)
        {
            MessageBox.Show("Mouse Move");
        }

        private void btnAtama_Click(object sender, EventArgs e)
        {
            var rnd = new Random();
            //btn1.Text = rnd.Next(int.Parse(txtBas.Text), int.Parse(txtBit.Text)).ToString();
            //btn2.Text = rnd.Next(int.Parse(txtBas.Text), int.Parse(txtBit.Text)).ToString();
            //btn3.Text = rnd.Next(int.Parse(txtBas.Text), int.Parse(txtBit.Text)).ToString();

            foreach (Control item in this.Controls)
            {
                if (item is Button && item.Tag != null && item.Tag.ToString() == "1")
                {
                    item.Text = rnd.Next(int.Parse(txtBas.Text), int.Parse(txtBit.Text)).ToString();
                }
            }
        }
    }
}