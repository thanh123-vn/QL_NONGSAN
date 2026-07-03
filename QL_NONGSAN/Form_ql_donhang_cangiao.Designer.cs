namespace QL_NONGSAN
{
    partial class Form_ql_donhang_cangiao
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_ql_donhang_cangiao));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            txt_timkiem = new Guna.UI2.WinForms.Guna2TextBox();
            btn_back = new Guna.UI2.WinForms.Guna2CircleButton();
            label1 = new Label();
            panel1 = new Panel();
            label2 = new Label();
            guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            dataGridView_donhang_cangiao = new DataGridView();
            panel1.SuspendLayout();
            guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_donhang_cangiao).BeginInit();
            SuspendLayout();
            // 
            // txt_timkiem
            // 
            txt_timkiem.BorderRadius = 10;
            txt_timkiem.CustomizableEdges = customizableEdges1;
            txt_timkiem.DefaultText = "";
            txt_timkiem.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txt_timkiem.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txt_timkiem.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txt_timkiem.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txt_timkiem.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_timkiem.Font = new Font("Segoe UI", 9F);
            txt_timkiem.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txt_timkiem.IconLeft = (Image)resources.GetObject("txt_timkiem.IconLeft");
            txt_timkiem.IconLeftSize = new Size(40, 40);
            txt_timkiem.Location = new Point(117, 20);
            txt_timkiem.Margin = new Padding(3, 4, 3, 4);
            txt_timkiem.Name = "txt_timkiem";
            txt_timkiem.PlaceholderText = "";
            txt_timkiem.SelectedText = "";
            txt_timkiem.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txt_timkiem.Size = new Size(956, 60);
            txt_timkiem.TabIndex = 23;
            // 
            // btn_back
            // 
            btn_back.DisabledState.BorderColor = Color.DarkGray;
            btn_back.DisabledState.CustomBorderColor = Color.DarkGray;
            btn_back.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btn_back.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btn_back.FillColor = Color.Transparent;
            btn_back.Font = new Font("Segoe UI", 9F);
            btn_back.ForeColor = Color.White;
            btn_back.Image = (Image)resources.GetObject("btn_back.Image");
            btn_back.ImageSize = new Size(30, 30);
            btn_back.Location = new Point(22, 126);
            btn_back.Name = "btn_back";
            btn_back.ShadowDecoration.CustomizableEdges = customizableEdges3;
            btn_back.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            btn_back.Size = new Size(53, 52);
            btn_back.TabIndex = 22;
            btn_back.Click += btn_back_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(106, 126);
            label1.Name = "label1";
            label1.Size = new Size(446, 38);
            label1.TabIndex = 21;
            label1.Text = "Quản lý đơn hàng online cần giao";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(txt_timkiem);
            panel1.Location = new Point(-11, -7);
            panel1.Name = "panel1";
            panel1.Size = new Size(1962, 113);
            panel1.TabIndex = 24;
            panel1.Paint += panel1_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(41, 26);
            label2.Name = "label2";
            label2.Size = new Size(394, 38);
            label2.TabIndex = 25;
            label2.Text = "Danh sách đơn hàng cần giao";
            // 
            // guna2Panel1
            // 
            guna2Panel1.BackColor = Color.White;
            guna2Panel1.BorderColor = Color.Silver;
            guna2Panel1.BorderRadius = 7;
            guna2Panel1.Controls.Add(dataGridView_donhang_cangiao);
            guna2Panel1.Controls.Add(label2);
            guna2Panel1.CustomizableEdges = customizableEdges4;
            guna2Panel1.Location = new Point(22, 224);
            guna2Panel1.Name = "guna2Panel1";
            guna2Panel1.ShadowDecoration.CustomizableEdges = customizableEdges5;
            guna2Panel1.ShadowDecoration.Shadow = new Padding(0, 0, 5, 5);
            guna2Panel1.Size = new Size(1866, 794);
            guna2Panel1.TabIndex = 26;
            // 
            // dataGridView_donhang_cangiao
            // 
            dataGridView_donhang_cangiao.BackgroundColor = Color.FromArgb(224, 224, 224);
            dataGridView_donhang_cangiao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_donhang_cangiao.Location = new Point(51, 89);
            dataGridView_donhang_cangiao.Name = "dataGridView_donhang_cangiao";
            dataGridView_donhang_cangiao.RowHeadersWidth = 51;
            dataGridView_donhang_cangiao.Size = new Size(1789, 681);
            dataGridView_donhang_cangiao.TabIndex = 26;
            dataGridView_donhang_cangiao.CellClick += dataGridView_donhang_cangiao_CellClick;
            // 
            // Form_ql_donhang_cangiao
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1920, 1051);
            Controls.Add(guna2Panel1);
            Controls.Add(panel1);
            Controls.Add(btn_back);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form_ql_donhang_cangiao";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form_ql_donhang_cangiao";
            Load += Form_ql_donhang_cangiao_Load;
            panel1.ResumeLayout(false);
            guna2Panel1.ResumeLayout(false);
            guna2Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_donhang_cangiao).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox txt_timkiem;
        private Guna.UI2.WinForms.Guna2CircleButton btn_back;
        private Label label1;
        private Panel panel1;
        private Label label2;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private DataGridView dataGridView_donhang_cangiao;
    }
}