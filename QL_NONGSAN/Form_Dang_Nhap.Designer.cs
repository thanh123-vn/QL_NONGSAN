namespace QL_NONGSAN
{
    partial class Form_Dang_Nhap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Dang_Nhap));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            txt_sdt = new Guna.UI2.WinForms.Guna2TextBox();
            txt_matkhau = new Guna.UI2.WinForms.Guna2TextBox();
            btn_dangnhap = new Guna.UI2.WinForms.Guna2Button();
            checkbox_ghi_nho_dn = new Guna.UI2.WinForms.Guna2CheckBox();
            label2 = new Label();
            linklabel_dang_ki = new LinkLabel();
            Pic_close = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Pic_close).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(960, 1051);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(1354, 205);
            label1.Name = "label1";
            label1.Size = new Size(388, 60);
            label1.TabIndex = 2;
            label1.Text = "Chào mừng trở lại";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // txt_sdt
            // 
            txt_sdt.BorderRadius = 10;
            txt_sdt.CustomizableEdges = customizableEdges1;
            txt_sdt.DefaultText = "Email/Số Điện Thoại";
            txt_sdt.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txt_sdt.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txt_sdt.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txt_sdt.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txt_sdt.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_sdt.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_sdt.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_sdt.Location = new Point(1272, 367);
            txt_sdt.Margin = new Padding(4, 6, 4, 6);
            txt_sdt.Name = "txt_sdt";
            txt_sdt.PlaceholderText = "";
            txt_sdt.SelectedText = "";
            txt_sdt.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txt_sdt.Size = new Size(533, 71);
            txt_sdt.TabIndex = 3;
            // 
            // txt_matkhau
            // 
            txt_matkhau.BorderRadius = 10;
            txt_matkhau.CustomizableEdges = customizableEdges3;
            txt_matkhau.DefaultText = "Mật Khẩu";
            txt_matkhau.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txt_matkhau.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txt_matkhau.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txt_matkhau.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txt_matkhau.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_matkhau.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_matkhau.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_matkhau.IconRight = Properties.Resources.mat_nham;
            txt_matkhau.IconRightSize = new Size(40, 40);
            txt_matkhau.Location = new Point(1272, 474);
            txt_matkhau.Margin = new Padding(4, 6, 4, 6);
            txt_matkhau.Name = "txt_matkhau";
            txt_matkhau.PlaceholderText = "";
            txt_matkhau.SelectedText = "";
            txt_matkhau.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txt_matkhau.Size = new Size(533, 71);
            txt_matkhau.TabIndex = 4;
            txt_matkhau.IconRightClick += txt_matkhau_IconRightClick;
            // 
            // btn_dangnhap
            // 
            btn_dangnhap.BorderRadius = 10;
            btn_dangnhap.CustomizableEdges = customizableEdges5;
            btn_dangnhap.DisabledState.BorderColor = Color.DarkGray;
            btn_dangnhap.DisabledState.CustomBorderColor = Color.DarkGray;
            btn_dangnhap.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btn_dangnhap.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btn_dangnhap.FillColor = Color.FromArgb(46, 125, 50);
            btn_dangnhap.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_dangnhap.ForeColor = Color.White;
            btn_dangnhap.Location = new Point(1272, 584);
            btn_dangnhap.Name = "btn_dangnhap";
            btn_dangnhap.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btn_dangnhap.Size = new Size(533, 56);
            btn_dangnhap.TabIndex = 5;
            btn_dangnhap.Text = "Đăng Nhập";
            btn_dangnhap.Click += btn_dangnhap_Click;
            // 
            // checkbox_ghi_nho_dn
            // 
            checkbox_ghi_nho_dn.AutoSize = true;
            checkbox_ghi_nho_dn.CheckedState.BorderColor = Color.FromArgb(94, 148, 255);
            checkbox_ghi_nho_dn.CheckedState.BorderRadius = 0;
            checkbox_ghi_nho_dn.CheckedState.BorderThickness = 0;
            checkbox_ghi_nho_dn.CheckedState.FillColor = Color.FromArgb(94, 148, 255);
            checkbox_ghi_nho_dn.Location = new Point(1272, 662);
            checkbox_ghi_nho_dn.Name = "checkbox_ghi_nho_dn";
            checkbox_ghi_nho_dn.Size = new Size(157, 24);
            checkbox_ghi_nho_dn.TabIndex = 7;
            checkbox_ghi_nho_dn.Text = "Ghi nhớ đăng nhập";
            checkbox_ghi_nho_dn.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            checkbox_ghi_nho_dn.UncheckedState.BorderRadius = 0;
            checkbox_ghi_nho_dn.UncheckedState.BorderThickness = 0;
            checkbox_ghi_nho_dn.UncheckedState.FillColor = Color.FromArgb(125, 137, 149);
            checkbox_ghi_nho_dn.CheckedChanged += checkbox_ghi_nho_dn_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.Location = new Point(1543, 666);
            label2.Name = "label2";
            label2.Size = new Size(166, 20);
            label2.TabIndex = 11;
            label2.Text = "Bạn chưa có tài khoản? ";
            // 
            // linklabel_dang_ki
            // 
            linklabel_dang_ki.AutoSize = true;
            linklabel_dang_ki.Font = new Font("Segoe UI", 9F);
            linklabel_dang_ki.LinkBehavior = LinkBehavior.NeverUnderline;
            linklabel_dang_ki.LinkColor = Color.FromArgb(46, 125, 50);
            linklabel_dang_ki.Location = new Point(1704, 666);
            linklabel_dang_ki.Name = "linklabel_dang_ki";
            linklabel_dang_ki.Size = new Size(101, 20);
            linklabel_dang_ki.TabIndex = 12;
            linklabel_dang_ki.TabStop = true;
            linklabel_dang_ki.Text = "Đăng Kí Ngay";
            linklabel_dang_ki.LinkClicked += linklabel_dang_ki_LinkClicked;
            // 
            // Pic_close
            // 
            Pic_close.Image = (Image)resources.GetObject("Pic_close.Image");
            Pic_close.Location = new Point(1841, 977);
            Pic_close.Name = "Pic_close";
            Pic_close.Size = new Size(67, 62);
            Pic_close.SizeMode = PictureBoxSizeMode.StretchImage;
            Pic_close.TabIndex = 30;
            Pic_close.TabStop = false;
            Pic_close.Click += Pic_close_Click;
            // 
            // Form_Dang_Nhap
            // 
            AcceptButton = btn_dangnhap;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1920, 1051);
            Controls.Add(Pic_close);
            Controls.Add(linklabel_dang_ki);
            Controls.Add(label2);
            Controls.Add(checkbox_ghi_nho_dn);
            Controls.Add(btn_dangnhap);
            Controls.Add(txt_matkhau);
            Controls.Add(txt_sdt);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form_Dang_Nhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form_Dang_Nhap_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)Pic_close).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Guna.UI2.WinForms.Guna2TextBox txt_sdt;
        private Guna.UI2.WinForms.Guna2TextBox txt_matkhau;
        private Guna.UI2.WinForms.Guna2Button btn_dangnhap;
        private Guna.UI2.WinForms.Guna2CheckBox checkbox_ghi_nho_dn;
        private Label label2;
        private LinkLabel linklabel_dang_ki;
        private PictureBox Pic_close;
    }
}
