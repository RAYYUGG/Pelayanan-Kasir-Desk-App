using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Data.Entity;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PELAYANAN_KASIR2
{
    public partial class Items : Form
    {
        TokoEntities database = new TokoEntities();
        public Items()
        {
            InitializeComponent();
            this.itemDataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.itemDataGridView_CellClick);

        }

        private void Items_Load(object sender, EventArgs e)
        {
            itemBindingSource.DataSource = database.Item.ToList();
            comboBox1.DataSource = database.Category.ToList();
            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "ID";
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
            comboBox1.Enabled = false;
            numericUpDown1.Enabled = false;
            numericUpDown2.Enabled = false;
            priceTextBox.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = true;
            button5.Enabled = true;

            nameTextBox.Enabled = true;
            comboBox1.Enabled = true;
            numericUpDown1.Enabled = true;
            numericUpDown2.Enabled = true;
            priceTextBox.Enabled = true;
            bindingSource1.AddNew();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (bindingSource1.Current is Item dataitem)
            {
                try
                {
                    dataitem.CategoryID = (int)comboBox1.SelectedValue;
                    dataitem.stock = (int)numericUpDown2.Value;
                    dataitem.ItemCount = (int)numericUpDown1.Value;

                    var exist = database.Item.FirstOrDefault(f => f.ID == dataitem.ID);
                    if (exist != null)
                    {
          
                        exist.CategoryID = dataitem.CategoryID;
                        exist.ItemCount = dataitem.ItemCount;
                        exist.Price = dataitem.Price;
                        exist.Name = dataitem.Name;
                        exist.stock = dataitem.stock;
                        database.Entry(exist).State = EntityState.Modified;
                    }
                    else
                    {
                        database.Item.AddOrUpdate(dataitem);
                    }
                    database.SaveChanges();
                    OnLoad(null);
                    bindingSource1.Clear();
                    numericUpDown1.Value = 0;
                    numericUpDown2.Value = 0;
                    MessageBox.Show("Data berhasil disimpan", "Item", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    itemBindingSource.DataSource = database.Item.ToList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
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
            comboBox1.Enabled = true;
            numericUpDown1.Enabled = true;
            numericUpDown2.Enabled = true;
            priceTextBox.Enabled = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (itemBindingSource.Current is Item dataitem)
            {
                if (itemDataGridView.SelectedRows.Count > 0)
                {
                    database.Item.Remove(dataitem);
                    database.SaveChanges();
                    OnLoad(null);
                    MessageBox.Show("Data berhasil dihapus", "Item", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void itemDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (itemBindingSource.Current is Item dataitem)
            {
                var data = database.Item.AsNoTracking().FirstOrDefault(f => f.ID == dataitem.ID);
                bindingSource1.Clear();
                bindingSource1.Add(data);
                comboBox1.Text = dataitem.Category.Name;
                numericUpDown1.Value = dataitem.ItemCount;
                numericUpDown2.Value = Convert.ToDecimal(dataitem.stock);
            }
        }

        private void itemDataGridView_CellFormatting_1(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (itemDataGridView.Rows[e.RowIndex].DataBoundItem is Item dataitem)
            {
                if (e.ColumnIndex == dataGridViewTextBoxColumn15.Index) e.Value = dataitem.Category.Name;
            }
        }
    }
}
