namespace Sube2.HelloWindowsApp
{
    partial class frmOyun
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnYakala = new Button();
            pnlOyun = new Panel();
            lblKoordinat = new Label();
            label1 = new Label();
            pnlOyun.SuspendLayout();
            SuspendLayout();
            // 
            // btnYakala
            // 
            btnYakala.Location = new Point(341, 152);
            btnYakala.Name = "btnYakala";
            btnYakala.Size = new Size(75, 72);
            btnYakala.TabIndex = 0;
            btnYakala.Text = "Yakala!";
            btnYakala.UseVisualStyleBackColor = true;
            btnYakala.MouseMove += btnYakala_MouseMove;
            // 
            // pnlOyun
            // 
            pnlOyun.BackColor = SystemColors.GradientInactiveCaption;
            pnlOyun.Controls.Add(lblKoordinat);
            pnlOyun.Controls.Add(label1);
            pnlOyun.Location = new Point(637, 1);
            pnlOyun.Name = "pnlOyun";
            pnlOyun.Size = new Size(164, 446);
            pnlOyun.TabIndex = 1;
            // 
            // lblKoordinat
            // 
            lblKoordinat.AutoSize = true;
            lblKoordinat.Location = new Point(67, 79);
            lblKoordinat.Name = "lblKoordinat";
            lblKoordinat.Size = new Size(38, 15);
            lblKoordinat.TabIndex = 1;
            lblKoordinat.Text = "label2";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(67, 51);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // frmOyun
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pnlOyun);
            Controls.Add(btnYakala);
            Name = "frmOyun";
            Text = "Buton Yakalama Oyunu";
            SizeChanged += frmOyun_SizeChanged;
            MouseMove += frmOyun_MouseMove;
            pnlOyun.ResumeLayout(false);
            pnlOyun.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnYakala;
        private Panel pnlOyun;
        private Label lblKoordinat;
        private Label label1;
    }
}