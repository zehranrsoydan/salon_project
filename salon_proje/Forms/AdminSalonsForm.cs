using MeetingApp.Data;
using MeetingApp.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MeetingApp.Forms
{
    public class AdminSalonsForm : Form
    {
        private DataGridView dgv;
        private Button btnAdd, btnEdit, btnDelete, btnRefresh;
        private List<Salon> _salons;

        public AdminSalonsForm()
        {
            this.Text = "🏠 Salon Yönetimi";
            this.Size = new Size(800, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            BuildUI();
            LoadSalons();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "Salon Listesi",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(15, 15),
                Size = new Size(300, 35)
            };

            dgv = new DataGridView
            {
                Location = new Point(15, 60),
                Size = new Size(755, 420),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9)
            };
            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 120, 215);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);

            btnAdd = CreateButton("➕ Yeni Salon", 15, Color.FromArgb(0, 150, 80));
            btnAdd.Click += BtnAdd_Click;

            btnEdit = CreateButton("✏️ Düzenle", 185, Color.FromArgb(0, 100, 180));
            btnEdit.Click += BtnEdit_Click;

            btnDelete = CreateButton("🗑️ Sil", 355, Color.FromArgb(200, 50, 50));
            btnDelete.Click += BtnDelete_Click;

            btnRefresh = CreateButton("🔄 Yenile", 495, Color.FromArgb(100, 100, 100));
            btnRefresh.Click += (s, e) => LoadSalons();

            this.Controls.AddRange(new Control[]
            {
                lblTitle, dgv, btnAdd, btnEdit, btnDelete, btnRefresh
            });
        }

        private Button CreateButton(string text, int x, Color color)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, 500),
                Size = new Size(155, 42),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void LoadSalons()
        {
            _salons = DatabaseHelper.GetAllSalons();

            var table = new System.Data.DataTable();
            table.Columns.Add("Id");
            table.Columns.Add("Salon Adı");
            table.Columns.Add("Açıklama");
            table.Columns.Add("Kapasite");
            table.Columns.Add("Durum");

            foreach (var s in _salons)
            {
                table.Rows.Add(
                    s.Id,
                    s.Name,
                    s.Description,
                    s.Capacity + " kişi",
                    s.IsActive ? "✅ Aktif" : "❌ Pasif"
                );
            }

            dgv.DataSource = table;

            if (dgv.Columns.Contains("Id"))
                dgv.Columns["Id"].Visible = false;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var form = new AddEditSalonForm(null);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadSalons();
                MessageBox.Show("Salon başarıyla eklendi!",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen düzenlemek istediğiniz salonu seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
            var salon = _salons.Find(s => s.Id == id);

            var form = new AddEditSalonForm(salon);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadSalons();
                MessageBox.Show("Salon güncellendi!",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz salonu seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
            string name = dgv.SelectedRows[0].Cells["Salon Adı"].Value.ToString();

            var confirm = MessageBox.Show(
                $"'{name}' salonunu silmek istediğinizden emin misiniz?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                DatabaseHelper.DeleteSalon(id);
                LoadSalons();
                MessageBox.Show("Salon silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}