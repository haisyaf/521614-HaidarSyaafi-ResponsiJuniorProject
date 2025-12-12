using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace responsi_dua
{
    public partial class Form1 : Form
    {
        DevRepository repo;

        public Form1()
        {
            InitializeComponent();
            repo = new DevRepository();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDataGrid();
            LoadComboProj();
            LoadComboStatus();
            ClearFields();
        }

        private void LoadDataGrid()
        {
            try
            {
                dgv_tim.DataSource = repo.LoadData();

                // hilangkan kolom id apapun
                dgv_tim.Columns["_id_proyek"].Visible = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void LoadComboProj()
        {
            cb_proyek.DisplayMember = "nama_proyek";
            cb_proyek.ValueMember = "id_proyek"; 
            cb_proyek.DataSource = repo.LoadProject();
        }

        private void LoadComboStatus()
        {
            //staus kontrak freelance dan fulltime
            cb_status.Items.Clear();
            cb_status.Items.Add("Freelance");
            cb_status.Items.Add("Fulltime");
        }

        private void ClearFields()
        {
            tb_namadev.Clear();
            tb_bug.Clear();
            tb_fitur.Clear();
            cb_proyek.SelectedIndex = -1;
            cb_status.SelectedIndex = -1;
        }

        private void bt_insert_Click(object sender, EventArgs e)
        {
            try
            {
                Developer dev = new Developer();
                dev.Nama = tb_namadev.Text;
                dev.Status = cb_status.Text;
                dev.Fitur = int.Parse(tb_fitur.Text);
                dev.Bug = int.Parse(tb_bug.Text);
                dev.IdProj = cb_proyek.SelectedValue.ToString();
                repo.InsertDev(dev);
                MessageBox.Show("Developer added successfully!");
                LoadDataGrid();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting developer: " + ex.Message);
            }
        }

        private void bt_update_Click(object sender, EventArgs e)
        {
            try
            {
                Developer dev = new Developer();
                dev.IdDev = dgv_tim.SelectedRows[0].Cells["id_developer"].Value.ToString();
                dev.Nama = tb_namadev.Text;
                dev.Status = cb_status.Text;
                dev.Fitur = int.Parse(tb_fitur.Text);
                dev.Bug = int.Parse(tb_bug.Text);
                dev.IdProj = cb_proyek.SelectedValue.ToString();
                repo.UpdateDev(dev);
                MessageBox.Show("Developer updated successfully!");
                LoadDataGrid();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating developer: " + ex.Message);
            }
        }

        private void bt_delete_Click(object sender, EventArgs e)
        {
            try
            {
                string id = dgv_tim.SelectedRows[0].Cells["id_developer"].Value.ToString();
                repo.DeleteDev(id);
                MessageBox.Show("Developer deleted successfully!");
                LoadDataGrid();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting developer: " + ex.Message);
            }
        }

        private void dgv_tim_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_tim.Rows[e.RowIndex];
                tb_namadev.Text = row.Cells["nama_dev"].Value.ToString();
                tb_fitur.Text = row.Cells["jumlah_fitur"].Value.ToString();
                tb_bug.Text = row.Cells["jumlah_bug"].Value.ToString();
                cb_status.Text = row.Cells["status_kontrak"].Value.ToString();
                cb_proyek.Text = row.Cells["nama_proyek"].Value.ToString();
            }
        }

        private void bt_load_Click(object sender, EventArgs e)
        {
            LoadDataGrid();
        }
    }
}
