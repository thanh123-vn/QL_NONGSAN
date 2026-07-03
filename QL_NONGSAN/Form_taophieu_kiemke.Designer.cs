namespace QL_NONGSAN
{
    partial class Form_taophieu_kiemke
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_taophieu_kiemke));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pictureBox1 = new PictureBox();
            guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            DateTimePicker_ngaykiemke = new Guna.UI2.WinForms.Guna2DateTimePicker();
            dataGridView_sanphamkiemke = new DataGridView();
            col_masanpham = new DataGridViewTextBoxColumn();
            col_tensanpham = new DataGridViewTextBoxColumn();
            col_tonhethong = new DataGridViewTextBoxColumn();
            col_thucte = new DataGridViewTextBoxColumn();
            col_chenhlech = new DataGridViewTextBoxColumn();
            col_lydo = new DataGridViewTextBoxColumn();
            btn_hoantatkiemke = new Guna.UI2.WinForms.Guna2Button();
            btn_huy = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView_sanphamkiemke).BeginInit();
            SuspendLayout();
            // 
            // guna2HtmlLabel1
            // 
            guna2HtmlLabel1.BackColor = Color.Transparent;
            guna2HtmlLabel1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel1.Location = new Point(297, 12);
            guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            guna2HtmlLabel1.Size = new Size(284, 30);
            guna2HtmlLabel1.TabIndex = 0;
            guna2HtmlLabel1.Text = "Kiểm kê kho nông sản định kì";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-6, 48);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(835, 21);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // guna2HtmlLabel2
            // 
            guna2HtmlLabel2.BackColor = Color.Transparent;
            guna2HtmlLabel2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel2.Location = new Point(12, 75);
            guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            guna2HtmlLabel2.Size = new Size(136, 30);
            guna2HtmlLabel2.TabIndex = 3;
            guna2HtmlLabel2.Text = "Kiểm kê ngày: ";
            // 
            // guna2HtmlLabel3
            // 
            guna2HtmlLabel3.BackColor = Color.Transparent;
            guna2HtmlLabel3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel3.Location = new Point(154, 75);
            guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            guna2HtmlLabel3.Size = new Size(3, 2);
            guna2HtmlLabel3.TabIndex = 4;
            guna2HtmlLabel3.Text = null;
            // 
            // DateTimePicker_ngaykiemke
            // 
            DateTimePicker_ngaykiemke.BorderRadius = 7;
            DateTimePicker_ngaykiemke.Checked = true;
            DateTimePicker_ngaykiemke.CustomizableEdges = customizableEdges1;
            DateTimePicker_ngaykiemke.FillColor = Color.Turquoise;
            DateTimePicker_ngaykiemke.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DateTimePicker_ngaykiemke.Format = DateTimePickerFormat.Long;
            DateTimePicker_ngaykiemke.Location = new Point(154, 75);
            DateTimePicker_ngaykiemke.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            DateTimePicker_ngaykiemke.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            DateTimePicker_ngaykiemke.Name = "DateTimePicker_ngaykiemke";
            DateTimePicker_ngaykiemke.ShadowDecoration.CustomizableEdges = customizableEdges2;
            DateTimePicker_ngaykiemke.Size = new Size(265, 45);
            DateTimePicker_ngaykiemke.TabIndex = 5;
            DateTimePicker_ngaykiemke.Value = new DateTime(2026, 5, 26, 14, 8, 50, 732);
            DateTimePicker_ngaykiemke.ValueChanged += DateTimePicker_ngaykiemke_ValueChanged;
            // 
            // dataGridView_sanphamkiemke
            // 
            dataGridView_sanphamkiemke.BackgroundColor = Color.White;
            dataGridView_sanphamkiemke.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_sanphamkiemke.Columns.AddRange(new DataGridViewColumn[] { col_masanpham, col_tensanpham, col_tonhethong, col_thucte, col_chenhlech, col_lydo });
            dataGridView_sanphamkiemke.Location = new Point(12, 163);
            dataGridView_sanphamkiemke.Name = "dataGridView_sanphamkiemke";
            dataGridView_sanphamkiemke.RowHeadersWidth = 51;
            dataGridView_sanphamkiemke.Size = new Size(803, 275);
            dataGridView_sanphamkiemke.TabIndex = 6;
            dataGridView_sanphamkiemke.CellEndEdit += dataGridView_sanphamkiemke_CellEndEdit;
            // 
            // col_masanpham
            // 
            col_masanpham.HeaderText = "Mã sản phẩm";
            col_masanpham.MinimumWidth = 6;
            col_masanpham.Name = "col_masanpham";
            col_masanpham.ReadOnly = true;
            col_masanpham.Width = 125;
            // 
            // col_tensanpham
            // 
            col_tensanpham.HeaderText = "Tên sản phẩm";
            col_tensanpham.MinimumWidth = 6;
            col_tensanpham.Name = "col_tensanpham";
            col_tensanpham.ReadOnly = true;
            col_tensanpham.Width = 125;
            // 
            // col_tonhethong
            // 
            col_tonhethong.HeaderText = "Tồn hệ thống";
            col_tonhethong.MinimumWidth = 6;
            col_tonhethong.Name = "col_tonhethong";
            col_tonhethong.ReadOnly = true;
            col_tonhethong.Width = 125;
            // 
            // col_thucte
            // 
            col_thucte.HeaderText = "Thực tế";
            col_thucte.MinimumWidth = 6;
            col_thucte.Name = "col_thucte";
            col_thucte.Width = 125;
            // 
            // col_chenhlech
            // 
            col_chenhlech.HeaderText = "Chênh lệch";
            col_chenhlech.MinimumWidth = 6;
            col_chenhlech.Name = "col_chenhlech";
            col_chenhlech.Width = 125;
            // 
            // col_lydo
            // 
            col_lydo.HeaderText = "Lý do";
            col_lydo.MinimumWidth = 6;
            col_lydo.Name = "col_lydo";
            col_lydo.Width = 125;
            // 
            // btn_hoantatkiemke
            // 
            btn_hoantatkiemke.BorderRadius = 7;
            btn_hoantatkiemke.CustomizableEdges = customizableEdges3;
            btn_hoantatkiemke.DisabledState.BorderColor = Color.DarkGray;
            btn_hoantatkiemke.DisabledState.CustomBorderColor = Color.DarkGray;
            btn_hoantatkiemke.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btn_hoantatkiemke.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btn_hoantatkiemke.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_hoantatkiemke.ForeColor = Color.White;
            btn_hoantatkiemke.Location = new Point(670, 75);
            btn_hoantatkiemke.Name = "btn_hoantatkiemke";
            btn_hoantatkiemke.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btn_hoantatkiemke.Size = new Size(145, 59);
            btn_hoantatkiemke.TabIndex = 7;
            btn_hoantatkiemke.Text = "Hoàn tất kiểm kê";
            btn_hoantatkiemke.Click += btn_hoantatkiemke_Click;
            // 
            // btn_huy
            // 
            btn_huy.BorderRadius = 7;
            btn_huy.CustomizableEdges = customizableEdges5;
            btn_huy.DisabledState.BorderColor = Color.DarkGray;
            btn_huy.DisabledState.CustomBorderColor = Color.DarkGray;
            btn_huy.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btn_huy.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btn_huy.FillColor = Color.DimGray;
            btn_huy.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_huy.ForeColor = Color.White;
            btn_huy.Location = new Point(579, 75);
            btn_huy.Name = "btn_huy";
            btn_huy.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btn_huy.Size = new Size(85, 59);
            btn_huy.TabIndex = 13;
            btn_huy.Text = "Hủy";
            btn_huy.Click += btn_huy_Click;
            // 
            // Form_taophieu_kiemke
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(827, 450);
            Controls.Add(btn_huy);
            Controls.Add(btn_hoantatkiemke);
            Controls.Add(dataGridView_sanphamkiemke);
            Controls.Add(DateTimePicker_ngaykiemke);
            Controls.Add(guna2HtmlLabel3);
            Controls.Add(guna2HtmlLabel2);
            Controls.Add(pictureBox1);
            Controls.Add(guna2HtmlLabel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form_taophieu_kiemke";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form_taophieu_kiemke";
            Load += Form_taophieu_kiemke_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView_sanphamkiemke).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private PictureBox pictureBox1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private Guna.UI2.WinForms.Guna2DateTimePicker DateTimePicker_ngaykiemke;
        private DataGridView dataGridView_sanphamkiemke;
        private Guna.UI2.WinForms.Guna2Button btn_hoantatkiemke;
        private Guna.UI2.WinForms.Guna2Button btn_huy;
        private DataGridViewTextBoxColumn col_masanpham;
        private DataGridViewTextBoxColumn col_tensanpham;
        private DataGridViewTextBoxColumn col_tonhethong;
        private DataGridViewTextBoxColumn col_thucte;
        private DataGridViewTextBoxColumn col_chenhlech;
        private DataGridViewTextBoxColumn col_lydo;
    }
}