namespace Sube2.HelloWindowsApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            textBox1 = new TextBox();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btnToplam = new Button();
            txtBit = new TextBox();
            txtBas = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnAtama = new Button();
            button7 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(-1, 1);
            button1.Name = "button1";
            button1.Size = new Size(140, 59);
            button1.TabIndex = 10;
            button1.Text = "Hello!";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(589, 97);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 16;
            // 
            // btn1
            // 
            btn1.Location = new Point(294, 235);
            btn1.Name = "btn1";
            btn1.Size = new Size(75, 23);
            btn1.TabIndex = 11;
            btn1.Tag = "1";
            btn1.Text = "0";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn_Click;
            // 
            // btn2
            // 
            btn2.Location = new Point(294, 278);
            btn2.Name = "btn2";
            btn2.Size = new Size(75, 23);
            btn2.TabIndex = 12;
            btn2.Tag = "1";
            btn2.Text = "0";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += btn_Click;
            // 
            // btn3
            // 
            btn3.Location = new Point(294, 320);
            btn3.Name = "btn3";
            btn3.Size = new Size(75, 23);
            btn3.TabIndex = 13;
            btn3.Tag = "1";
            btn3.Text = "0";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += btn_Click;
            // 
            // btnToplam
            // 
            btnToplam.Location = new Point(294, 363);
            btnToplam.Name = "btnToplam";
            btnToplam.Size = new Size(75, 23);
            btnToplam.TabIndex = 14;
            btnToplam.Text = "Toplam";
            btnToplam.UseVisualStyleBackColor = true;
            btnToplam.Click += button5_Click;
            // 
            // txtBit
            // 
            txtBit.Location = new Point(294, 98);
            txtBit.Name = "txtBit";
            txtBit.Size = new Size(52, 23);
            txtBit.TabIndex = 1;
            // 
            // txtBas
            // 
            txtBas.Location = new Point(294, 64);
            txtBas.Name = "txtBas";
            txtBas.Size = new Size(52, 23);
            txtBas.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(231, 72);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 8;
            label1.Text = "Başlangıç";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(259, 105);
            label2.Name = "label2";
            label2.Size = new Size(29, 15);
            label2.TabIndex = 9;
            label2.Text = "Bitiş";
            // 
            // btnAtama
            // 
            btnAtama.Location = new Point(294, 138);
            btnAtama.Name = "btnAtama";
            btnAtama.Size = new Size(75, 23);
            btnAtama.TabIndex = 2;
            btnAtama.Text = "Atama Yap";
            btnAtama.UseVisualStyleBackColor = true;
            btnAtama.Click += btnAtama_Click;
            // 
            // button7
            // 
            button7.Location = new Point(667, 252);
            button7.Name = "button7";
            button7.Size = new Size(75, 23);
            button7.TabIndex = 17;
            button7.Text = "button7";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            button7.MouseMove += button7_MouseMove;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button7);
            Controls.Add(btnAtama);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtBas);
            Controls.Add(txtBit);
            Controls.Add(btnToplam);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox textBox1;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btnToplam;
        private TextBox txtBit;
        private TextBox txtBas;
        private Label label1;
        private Label label2;
        private Button btnAtama;
        private Button button7;
    }
}