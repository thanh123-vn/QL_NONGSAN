using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QL_NONGSAN
{
    public partial class Form_Blur_Background : Form
    {
        public Form_Blur_Background()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.None;

            this.StartPosition = FormStartPosition.Manual;

            this.BackColor = Color.Black;

            this.Opacity = 0.45;

            this.ShowInTaskbar = false;

            this.TopMost = false;
        }


        private void Form_Blur_Background_Load(object sender, EventArgs e)
        {

        }
    }
}
