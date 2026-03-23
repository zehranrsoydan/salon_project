using MeetingApp.Data;
using MeetingApp.Models;
using MeetingApp.Services;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace MeetingApp.Forms
{
    public class AdminUsersForm : Form
    {
        private DataGridView dgv;
        private Button btnAdd, btnDelete, btnRefresh;
        private List<User> _users;

        public AdminUsersForm()
        {
            this.Text = "👤 Kullanıcı Yönetimi";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            BuildUI();
            LoadUsers();
        }

        private void BuildUI()
        {
            // Başlık
            var lblTitle = new Label
            {
                Text = "Kullanıcı Listesi",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(15, 15),
                Size = new Size(300, 35)
            };

            // DataGridView
            dgv = new DataGridView
            {
                Location = new Point(15, 60),
                Size = new Size(855, 430),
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

            // Butonlar
            btnAdd = new Button
            {
                Text = "➕ Yeni Kullanıcı",
                Location = new Point(15, 505),
                Size = new Size(160, 42),
                BackColor = Color.FromArgb(0, 150, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            btnDelete = new Button
            {
                Text = "🗑️ Kullanıcı Sil",
                Location = new Point(185, 505),
                Size = new Size(160, 42),
                BackColor = Color.FromArgb(200, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;

            btnRefresh = new Button
            {
                Text = "🔄 Yenile",
                Location = new Point(355, 505),
                Size = new Size(120, 42),
                BackColor = Color.FromArgb(100, 100, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadUsers();

            this.Controls.AddRange(new Control[]
            {
                lblTitle, dgv, btnAdd, btnDelete, btnRefresh
            });
        }

        private void LoadUsers()
        {
            _users = AuthService.GetAllUsers();

            var table = new System.Data.DataTable();
            table.Columns.Add("Id");
            table.Columns.Add("Ad Soyad");
            table.Columns.Add("Kullanıcı Adı");
            table.Columns.Add("E-Posta");
            table.Columns.Add("T.C. No");
            table.Columns.Add("Durum");
            table.Columns.Add("Erken Çıkış Cezası");
            table.Columns.Add("Kayıt Tarihi");

            foreach (var u in _users)
            {
                table.Rows.Add(
                    u.Id,
                    u.FullName,
                    u.Username,
                    u.Email,
                    u.TC,
                    u.IsApproved ? "✅ Aktif" : "⏳ Bekliyor",
                    u.IsEarlyLeaver ? "⚠️ Cezalı" : "✔️ Temiz",
                    u.CreatedAt.ToString("dd.MM.yyyy HH:mm")
                );
            }

            dgv.DataSource = table;

            // Id sütununu gizle
            if (dgv.Columns.Contains("Id"))
                dgv.Columns["Id"].Visible = false;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddUserForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadUsers();
                MessageBox.Show("Kullanıcı başarıyla eklendi!",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz kullanıcıyı seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
            string name = dgv.SelectedRows[0].Cells["Ad Soyad"].Value.ToString();

            var confirm = MessageBox.Show(
                $"'{name}' adlı kullanıcıyı silmek istediğinizden emin misiniz?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                AuthService.DeleteUser(id);
                LoadUsers();
                MessageBox.Show("Kullanıcı silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}