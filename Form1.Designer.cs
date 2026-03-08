namespace ndp_proje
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
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            IBLskor = new Label();
            IBLpara = new Label();
            IBLdalga = new Label();
            IBLcan = new Label();
            panel2 = new Panel();
            btnLazerKulesi = new Button();
            btnBuyuKulesi = new Button();
            btnTopKulesi = new Button();
            btnOkKulesi = new Button();
            oyunTimer = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlText;
            panel1.Controls.Add(IBLskor);
            panel1.Controls.Add(IBLpara);
            panel1.Controls.Add(IBLdalga);
            panel1.Controls.Add(IBLcan);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(982, 76);
            panel1.TabIndex = 0;
            // 
            // IBLskor
            // 
            IBLskor.AutoSize = true;
            IBLskor.Font = new Font("Microsoft Sans Serif", 12F);
            IBLskor.ForeColor = Color.Lavender;
            IBLskor.Location = new Point(788, 23);
            IBLskor.Name = "IBLskor";
            IBLskor.Size = new Size(100, 25);
            IBLskor.TabIndex = 3;
            IBLskor.Text = "Skor:0      ";
            // 
            // IBLpara
            // 
            IBLpara.AutoSize = true;
            IBLpara.Font = new Font("Microsoft Sans Serif", 12F);
            IBLpara.ForeColor = Color.Lavender;
            IBLpara.Location = new Point(79, 23);
            IBLpara.Name = "IBLpara";
            IBLpara.Size = new Size(87, 25);
            IBLpara.TabIndex = 0;
            IBLpara.Text = "Altın:0    ";
            // 
            // IBLdalga
            // 
            IBLdalga.AutoSize = true;
            IBLdalga.Font = new Font("Microsoft Sans Serif", 12F);
            IBLdalga.ForeColor = Color.Lavender;
            IBLdalga.Location = new Point(571, 23);
            IBLdalga.Name = "IBLdalga";
            IBLdalga.Size = new Size(80, 25);
            IBLdalga.TabIndex = 2;
            IBLdalga.Text = "Dalga:1";
            // 
            // IBLcan
            // 
            IBLcan.AutoSize = true;
            IBLcan.Font = new Font("Microsoft Sans Serif", 12F);
            IBLcan.ForeColor = Color.Lavender;
            IBLcan.Location = new Point(330, 23);
            IBLcan.Name = "IBLcan";
            IBLcan.Size = new Size(66, 25);
            IBLcan.TabIndex = 1;
            IBLcan.Text = "Can:5";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ControlText;
            panel2.Controls.Add(btnLazerKulesi);
            panel2.Controls.Add(btnBuyuKulesi);
            panel2.Controls.Add(btnTopKulesi);
            panel2.Controls.Add(btnOkKulesi);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 552);
            panel2.Name = "panel2";
            panel2.Size = new Size(982, 115);
            panel2.TabIndex = 1;
            // 
            // btnLazerKulesi
            // 
            btnLazerKulesi.BackColor = SystemColors.InactiveCaptionText;
            btnLazerKulesi.ForeColor = SystemColors.ButtonFace;
            btnLazerKulesi.Location = new Point(788, 19);
            btnLazerKulesi.Name = "btnLazerKulesi";
            btnLazerKulesi.Size = new Size(113, 74);
            btnLazerKulesi.TabIndex = 3;
            btnLazerKulesi.Text = "LAZER ÜSSÜ \r\n300 Altın";
            btnLazerKulesi.UseVisualStyleBackColor = false;
            btnLazerKulesi.Click += btnLazerKulesi_Click_1;
            // 
            // btnBuyuKulesi
            // 
            btnBuyuKulesi.BackColor = SystemColors.InactiveCaptionText;
            btnBuyuKulesi.ForeColor = SystemColors.ButtonFace;
            btnBuyuKulesi.Location = new Point(330, 19);
            btnBuyuKulesi.Name = "btnBuyuKulesi";
            btnBuyuKulesi.Size = new Size(113, 74);
            btnBuyuKulesi.TabIndex = 2;
            btnBuyuKulesi.Text = "BÜYÜ ÜSSÜ 200 Altın";
            btnBuyuKulesi.UseVisualStyleBackColor = false;
            btnBuyuKulesi.Click += btnBuyuKulesi_Click;
            // 
            // btnTopKulesi
            // 
            btnTopKulesi.BackColor = SystemColors.InactiveCaptionText;
            btnTopKulesi.ForeColor = SystemColors.ButtonFace;
            btnTopKulesi.Location = new Point(538, 19);
            btnTopKulesi.Name = "btnTopKulesi";
            btnTopKulesi.Size = new Size(113, 74);
            btnTopKulesi.TabIndex = 1;
            btnTopKulesi.Text = "TOP ÜSSÜ \r\n250 Altın";
            btnTopKulesi.UseVisualStyleBackColor = false;
            btnTopKulesi.Click += btnTopKulesi_Click;
            // 
            // btnOkKulesi
            // 
            btnOkKulesi.BackColor = SystemColors.InactiveCaptionText;
            btnOkKulesi.ForeColor = SystemColors.ButtonFace;
            btnOkKulesi.Location = new Point(79, 19);
            btnOkKulesi.Name = "btnOkKulesi";
            btnOkKulesi.Size = new Size(113, 74);
            btnOkKulesi.TabIndex = 0;
            btnOkKulesi.Text = "OK ÜSSÜ \r\n100 Altın";
            btnOkKulesi.UseVisualStyleBackColor = false;
            btnOkKulesi.Click += btnOkKulesi_Click;
            // 
            // oyunTimer
            // 
            oyunTimer.Enabled = true;
            oyunTimer.Interval = 20;
            oyunTimer.Tick += oyunTimer_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(982, 667);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "kule savunma";
            Paint += Form1_Paint;
            MouseClick += Form1_MouseClick;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label IBLskor;
        private Label IBLdalga;
        private Label IBLcan;
        private Label IBLpara;
        private Panel panel2;
        private System.Windows.Forms.Timer oyunTimer;
        private Button btnBuyuKulesi;
        private Button btnTopKulesi;
        private Button btnOkKulesi;
        private Button btnLazerKulesi;
    }
}
