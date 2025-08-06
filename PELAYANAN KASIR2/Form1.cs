using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PELAYANAN_KASIR2
{
    public partial class Form1 : Form
    {
        TokoEntities database = new TokoEntities();
        public Form1()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, EventArgs e)
        {
            string username = emailTextBox.Text;
            string password = passwordTextBox.Text;

            var akun = database.Customer.FirstOrDefault(f => f.Email == username && f.Password == password);
            if (akun != null)
            {
                AdminMain admin = new AdminMain();
                admin.Show();
                this.Hide();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            customerBindingSource.DataSource = database.Customer.Select(f => new { f.Email, f.Password }).FirstOrDefault();
            customerBindingSource.Clear();
        }
    }
}
