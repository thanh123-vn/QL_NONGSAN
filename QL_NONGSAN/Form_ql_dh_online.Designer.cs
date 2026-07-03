namespace QL_NONGSAN
{
    partial class Form_ql_dh_online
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_ql_dh_online));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            txt_timkiem = new Guna.UI2.WinForms.Guna2TextBox();
            btn_back = new Guna.UI2.WinForms.Guna2CircleButton();
            label1 = new Label();
            dataGridView_donhang_online_ql = new DataGridView();
            guna2CustomGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_donhang_online_ql).BeginInit();
            SuspendLayout();
            // 
            // guna2CustomGradientPanel1
            // 
            guna2CustomGradientPanel1.BorderColor = Color.DimGray;
            guna2CustomGradientPanel1.BorderThickness = 1;
            guna2CustomGradientPanel1.Controls.Add(txt_timkiem);
            guna2CustomGradientPanel1.Controls.Add(btn_back);
            guna2CustomGradientPanel1.Controls.Add(label1);
            guna2CustomGradientPanel1.CustomizableEdges = customizableEdges4;
            guna2CustomGradientPanel1.Location = new Point(-8, -5);
            guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            guna2CustomGradientPanel1.ShadowDecoration.CustomizableEdges = customizableEdges5;
            guna2CustomGradientPanel1.Size = new Size(1947, 100);
            guna2CustomGradientPanel1.TabIndex = 0;
            // 
            // txt_timkiem
            // 
            txt_timkiem.BorderRadius = 5;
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
            txt_timkiem.Location = new Point(530, 26);
            txt_timkiem.Margin = new Padding(3, 4, 3, 4);
            txt_timkiem.Name = "txt_timkiem";
            txt_timkiem.PlaceholderText = "";
            txt_timkiem.SelectedText = "";
            txt_timkiem.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txt_timkiem.Size = new Size(353, 60);
            txt_timkiem.TabIndex = 20;
            txt_timkiem.TextChanged += txt_timkiem_TextChanged;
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
            btn_back.Location = new Point(20, 34);
            btn_back.Name = "btn_back";
            btn_back.ShadowDecoration.CustomizableEdges = customizableEdges3;
            btn_back.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            btn_back.Size = new Size(53, 52);
            btn_back.TabIndex = 19;
            btn_back.Click += btn_back_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(107, 34);
            label1.Name = "label1";
            label1.Size = new Size(330, 38);
            label1.TabIndex = 0;
            label1.Text = "Quản lý đơn hàng online";
            // 
            // dataGridView_donhang_online_ql
            // 
            dataGridView_donhang_online_ql.BackgroundColor = Color.FromArgb(224, 224, 224);
            dataGridView_donhang_online_ql.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_donhang_online_ql.Location = new Point(12, 116);
            dataGridView_donhang_online_ql.Name = "dataGridView_donhang_online_ql";
            dataGridView_donhang_online_ql.RowHeadersWidth = 51;
            dataGridView_donhang_online_ql.Size = new Size(1896, 923);
            dataGridView_donhang_online_ql.TabIndex = 1;
            dataGridView_donhang_online_ql.CellClick += dataGridView_donhang_online_ql_CellClick;
            dataGridView_donhang_online_ql.CellPainting += dataGridView_donhang_online_ql_CellPainting;
            // 
            // Form_ql_dh_online
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1920, 1051);
            Controls.Add(dataGridView_donhang_online_ql);
            Controls.Add(guna2CustomGradientPanel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form_ql_dh_online";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form_ql_dh_online";
            Load += Form_ql_dh_online_Load;
            guna2CustomGradientPanel1.ResumeLayout(false);
            guna2CustomGradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_donhang_online_ql).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Label label1;
        private Guna.UI2.WinForms.Guna2TextBox txt_timkiem;
        private Guna.UI2.WinForms.Guna2CircleButton btn_back;
        private DataGridView dataGridView_donhang_online_ql;
    }
}