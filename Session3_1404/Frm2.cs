using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Session3_1404
{
    public partial class Frm2 : Form
    {
        public Frm2()
        {
            InitializeComponent();
        }

        private void Frm2_Load(object sender, EventArgs e)
        {
            var frm1 = Application.OpenForms[nameof(FrmFirst)];
        }
    }
}
