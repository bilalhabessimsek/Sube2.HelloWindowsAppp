using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sube2.HelloWindowsApp
{
    public partial class frmOyun : Form
    {
        int skor = 0;
        public frmOyun()
        {
            InitializeComponent();
        }

        private void btnYakala_MouseMove(object sender, MouseEventArgs e)
        {
            skor++;
            btnYakala.Text = skor.ToString();
            var rnd = new Random();
            btnYakala.Location = new Point(rnd.Next(this.ClientSize.Width - btnYakala.Width - pnlOyun.Width), rnd.Next(this.ClientSize.Height - btnYakala.Height));

        }

        private void frmOyun_SizeChanged(object sender, EventArgs e)
        {
            pnlOyun.Location = new Point(this.ClientSize.Width - pnlOyun.Width, 0);
            pnlOyun.Height = this.ClientSize.Height;

        }

        private void frmOyun_MouseMove(object sender, MouseEventArgs e)
        {
            lblKoordinat.Text = $"X:{e.X} Y:{e.Y}";
        }
    }
}
