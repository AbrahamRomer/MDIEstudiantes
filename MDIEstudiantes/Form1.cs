using System;
using System.Linq;
using System.Windows.Forms;

namespace MDIEstudiantes
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private T GetOpenChild<T>() where T : Form
        {
            return this.MdiChildren.OfType<T>().FirstOrDefault();
        }

        private void btnForm2_Click(object sender, EventArgs e)
        {
            var open = GetOpenChild<Form2>();
            if (open == null)
            {
                var f2 = new Form2 { MdiParent = this };
                f2.Show();
            }
            else open.BringToFront();
        }

        private void btnForm3_Click(object sender, EventArgs e)
        {
            var open = GetOpenChild<Form3>();
            if (open == null)
            {
                var f3 = new Form3 { MdiParent = this };
                f3.Show();
            }
            else open.BringToFront();
        }

        private void btnForm4_Click(object sender, EventArgs e)
        {
            var open = GetOpenChild<Form4>();
            if (open == null)
            {
                var f4 = new Form4 { MdiParent = this };
                f4.Show();
            }
            else open.BringToFront();
        }
    }
}
