using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Windows.Forms;
using System.Data.Entity.Migrations;

namespace PELAYANAN_KASIR2
{
    public partial class Kasir : Form
    {
        TokoEntities database = new TokoEntities();
        public Kasir()
        {
            InitializeComponent();
        }

        private void Kasir_Load(object sender, EventArgs e)
        {
            lasttBindingSource.DataSource = database.lastt.ToList();
            comboBox1.DataSource = database.Customer.ToList();
            comboBox1.DisplayMember = "Nama";
            comboBox1.ValueMember = "ID";

            comboBox2.DataSource = database.Item.ToList();
            comboBox2.DisplayMember = "Name";
            comboBox2.ValueMember = "ID";

            def();
        }

        private void def()
        {
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = false;
            button5.Enabled = false;

            comboBox1.Enabled = false;
            comboBox2.Enabled = false;
            priceTextBox.Enabled = false;
            numericUpDown1.Enabled = false;
            label2.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = true;
            button5.Enabled = true;

            comboBox1.Enabled = true;
            comboBox2.Enabled = true;
            priceTextBox.Enabled = true;
            numericUpDown1.Enabled = true;

            bindingSource1.AddNew();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (bindingSource1.Current is lastt datapelayan)
            {
                try
                {
                    datapelayan.CustomerID = (int)comboBox1.SelectedValue;
                    datapelayan.ItemID = (int)comboBox2.SelectedValue;
                    datapelayan.Quantity = (int)numericUpDown1.Value;
                    datapelayan.Price = Convert.ToInt32(label2.Text);
                    datapelayan.tanggalpembelian = DateTime.Now;
                
                    var exist = database.lastt.FirstOrDefault(f => f.ID == datapelayan.ID);
                    var item = database.Item.FirstOrDefault(i => i.ID == datapelayan.ItemID); 

                    if (item != null)
                    {
                        if (item.stock >= datapelayan.Quantity)
                        {
                            item.stock -= datapelayan.Quantity;

                            database.Entry(item).State = EntityState.Modified;
                        }
                        else
                        {
                            MessageBox.Show("Stock tidak cukup untuk pembelian ini.");
                            return;
                        }
                    }
                    if (exist != null)
                    {
                        exist.CustomerID = datapelayan.CustomerID;
                        exist.ItemID = datapelayan.ItemID;
                        exist.Quantity = datapelayan.Quantity;
                        exist.Price = datapelayan.Price;
                        exist.tanggalpembelian = datapelayan.tanggalpembelian;
                        database.Entry(exist).State = EntityState.Modified;
                    }
                    else
                    {
                        database.lastt.AddOrUpdate(datapelayan);
                    }
                    database.SaveChanges();
                    numericUpDown1.Value = 0;
                    label2.Text = "0";
                    priceTextBox.Clear();
                    OnLoad(null);
                    MessageBox.Show("data berhasil disimpan");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
                
            
        }

        private void lasttDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged_2(object sender, EventArgs e)
        {
            var selectedValue = comboBox2.SelectedValue;

            if (selectedValue != null && int.TryParse(selectedValue.ToString(), out int id))
            {
                var Total = database.Item.Where(f => f.ID == id)
                                         .Select(f => f.Price)
                                         .FirstOrDefault();
                priceTextBox.Text = Total.ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (lasttBindingSource.Current is lastt datalast)
            {
                DialogResult res = MessageBox.Show("Apakah anda ingin menghapus data ini?", "Kasir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res == DialogResult.Yes)
                {
                    if (lasttDataGridView.SelectedRows.Count > 0)
                    {
                        database.lastt.Remove(datalast);
                        database.SaveChanges();
                        OnLoad(null);
                        MessageBox.Show("Data berhasil dihapus", "Kasir", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void lasttDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (lasttDataGridView.Rows[e.RowIndex].DataBoundItem is lastt datakasir)
            {
                if (e.ColumnIndex == dataGridViewTextBoxColumn7.Index) e.Value = datakasir.Customer.Nama;
                if (e.ColumnIndex == dataGridViewTextBoxColumn8.Index) e.Value = datakasir.Item.Name;
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            int harga = Convert.ToInt32(priceTextBox.Text) * (int)numericUpDown1.Value;
            label2.Text = harga.ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            def();
        }
    }
}
