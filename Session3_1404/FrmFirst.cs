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
    public partial class FrmFirst : Form
    {
        public List<Student> students = new List<Student>();
        public FrmFirst()
        {
            InitializeComponent();
        }

        bool ValidateInputs(string text, out string msg)
        {
            if (string.IsNullOrEmpty(text))
            {
                msg = "متن اجباریه";
                return false;
            }
            if (text.Length < 3)
            {
                msg = "طولش بیشتر سه باشه";
                return false;
            }
            msg = "";
            return true;
        }

        void PrintNames(params string[] names)
        {

            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new Frm2().Show();
            TextBox txt;
            Button btn;

            if (sender is Button)
            {
                btn = (Button)sender;
            }
            else
            {
                txt = sender as TextBox;
            }


            //var btn = sender as TextBox;
            //btn.Enabled = false;
            //if (btn != null)
            //{

            //}

            //var btn1 = (TextBox)sender;
            //btn1.Enabled = false;


            //try
            //{
            //    int i = 0;

            //    int j = 5 / i;
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("خطای سیستمی رخ داده");
            //}

            //PrintNames("ali", "reza", "hasan");

            //string template = "سلام {0} جان شما {1} سالته";
            //string text = string.Format(template, "علی", txtText.Text);
            //MessageBox.Show(text);
            //return;

            //int number;
            //var isValidNumber = int.TryParse("10", out number);






            //if (!isValidNumber)
            //{
            //    MessageBox.Show("enter valid number");
            //    return;
            //}
            //MessageBox.Show(number.ToString());

            //string msg;
            //bool isValid = ValidateInputs("ssss", out msg);
            //if (!isValid)
            //{
            //    MessageBox.Show(msg);
            //    return;
            //}



            //string msg = txtText.Text;

            //Print(ref msg);

            //Console.WriteLine("outmethod" + msg);

        }

        private void Print(ref string msg)
        {
            msg = DateTime.Now + "-" + msg;
            Console.WriteLine("inmethod" + msg);
        }

        private void FrmFirst_Load(object sender, EventArgs e)
        {
            FillDGV();

            //class
            //field
            //property
            //ctor
        }

        private void FillDGV()
        {
            dgvStudents.DataSource = students.ToList();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            var frm = new FrmStudent();

            frm.Text = "ثبت دانش آموز";
            frm.ShowDialog();

            FillDGV();
        }
    }
}
