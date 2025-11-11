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
    public partial class FrmStudent : Form
    {
        public FrmStudent()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var student = new Student();

            student.StudentCode = int.Parse(txtStudentCode.Text);
            student.FirstName = txtName.Text;
            student.LastName = txtLastName.Name;
            student.NationalCode = txtNationalCode.Text;

            var frmFirst = Application.OpenForms["FrmFirst"] as FrmFirst;

            frmFirst.students.Add(student);

        }
    }
}
