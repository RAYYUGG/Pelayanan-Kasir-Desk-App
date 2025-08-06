using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PELAYANAN_KASIR2
{
    public partial class CategoryForm : Form
    {
        TokoEntities database = new TokoEntities();
        public CategoryForm()
        {
            InitializeComponent();
            this.categoryDataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.categoryDataGridView_CellClick);

        }

        private void CategoryForm_Load(object sender, EventArgs e)
        {
            categoryBindingSource.DataSource = database.Category.ToList();
            def();
        }

        private void def()
        {
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = false;
            button5.Enabled = false;

            nameTextBox.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = true;
            button5.Enabled = true;

            nameTextBox.Enabled = true;
            bindingSource1.AddNew();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (bindingSource1.Current is Category datacategory)
            {
                try
                {
                    var existcategory = database.Category.FirstOrDefault(f => f.ID == datacategory.ID);
                    if (existcategory != null)
                    {
                        existcategory.Name = datacategory.Name;
                    }
                    else
                    {
                        database.Category.AddOrUpdate(datacategory);
                    }
                    database.SaveChanges();
                    OnLoad(null);
                    bindingSource1.Clear();
                    MessageBox.Show("Data berhasil disimpan");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (categoryBindingSource.Current is Category datacategory)
            {
                if (categoryDataGridView.SelectedRows.Count > 0)
                {
                    database.Category.Remove(datacategory);
                    database.SaveChanges();
                    OnLoad(null);
                    MessageBox.Show("Data behasil dihapus", "Category", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
             }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = true;
            button5.Enabled = true;

            nameTextBox.Enabled = true;
        }

        private void categoryDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (categoryBindingSource.Current is Category datacategory)
            {
               var data = database.Category.AsNoTracking().FirstOrDefault(f => f.ID == datacategory.ID);
               bindingSource1.Clear();
               bindingSource1.Add(data);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            def();
            bindingSource1.Clear();
        }

        private void categoryDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
