namespace QL_NONGSAN
{
    partial class Form_hienthi_donhon_online_kh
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_hienthi_donhon_online_kh));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            panel1 = new Panel();
            btn_back = new Guna.UI2.WinForms.Guna2CircleButton();
            label1 = new Label();
            dataGridView_donhang_da_dat = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_donhang_da_dat).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btn_back);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-1, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1930, 93);
            panel1.TabIndex = 0;
            // 
            // btn_back
            // 
            btn_back.DisabledState.BorderColor = Color.DarkGray;
            btn_back.DisabledState.CustomBorderColor = Color.DarkGray;
            btn_back.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btn_back.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btn_back.FillColor = Color.White;
            btn_back.Font = new Font("Segoe UI", 9F);
            btn_back.ForeColor = Color.White;
            btn_back.Image = (Image)resources.GetObject("btn_back.Image");
            btn_back.ImageSize = new Size(30, 30);
            btn_back.Location = new Point(12, 18);
            btn_back.Name = "btn_back";
            btn_back.ShadowDecoration.CustomizableEdges = customizableEdges1;
            btn_back.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            btn_back.Size = new Size(68, 58);
            btn_back.TabIndex = 3;
            btn_back.Click += btn_back_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(96, 27);
            label1.Name = "label1";
            label1.Size = new Size(288, 38);
            label1.TabIndex = 0;
            label1.Text = "Đơn hàng bạn đã đặt";
            // 
            // dataGridView_donhang_da_dat
            // 
            dataGridView_donhang_da_dat.BackgroundColor = Color.FromArgb(224, 224, 224);
            dataGridView_donhang_da_dat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_donhang_da_dat.Location = new Point(12, 120);
            dataGridView_donhang_da_dat.Name = "dataGridView_donhang_da_dat";
            dataGridView_donhang_da_dat.RowHeadersWidth = 51;
            dataGridView_donhang_da_dat.Size = new Size(1896, 919);
            dataGridView_donhang_da_dat.TabIndex = 1;
            dataGridView_donhang_da_dat.CellContentClick += dataGridView_donhang_da_dat_CellContentClick;
            dataGridView_donhang_da_dat.CellFormatting += dataGridView_donhang_da_dat_CellFormatting;
            // 
            // Form_hienthi_donhon_online_kh
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1920, 1051);
            Controls.Add(dataGridView_donhang_da_dat);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form_hienthi_donhon_online_kh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form_hienthi_donhon_online_kh";
            Load += Form_hienthi_donhon_online_kh_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_donhang_da_dat).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Guna.UI2.WinForms.Guna2CircleButton btn_back;
        private DataGridView dataGridView_donhang_da_dat;
    }
}