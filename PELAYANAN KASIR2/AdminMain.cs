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
    public partial class AdminMain : Form
    {
        public AdminMain()
        {
            InitializeComponent();
        }

        private void barangToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void categoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CategoryForm category = new CategoryForm();
            category.ShowDialog();
            category.Hide();
        }

        private void itemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Items item = new Items();
            item.ShowDialog();
            item.Hide();

        }

        private void pelayananToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Kasir kasir = new Kasir();
            kasir.ShowDialog();
            kasir.Hide();
        }
    }
}
