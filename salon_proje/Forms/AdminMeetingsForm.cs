using MeetingApp.Data;
using MeetingApp.Models;
using MeetingApp.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MeetingApp.Forms
{
    public class AdminMeetingsForm : Form
    {
        private DataGridView dgv;
        private Button btnAdd, btnDelete, btnShowQr, btnRefresh;
        private List<Meeting> _meetings;

        public AdminMeetingsForm()
        {
            this.Text = "📅 Toplantı Yönetimi";
            this.Size = new Size(950, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            BuildUI();
            LoadMeetings();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "Toplantı Listesi",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(15, 15),
                Size = new Size(300, 35)
            };

            dgv = new DataGridView
            {
                Location = new Point(15, 60),
                Size = new Size(905, 420),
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

            btnAdd = CreateButton("➕ Yeni Toplantı", 15, Color.FromArgb(0, 150, 80));
            btnAdd.Click += BtnAdd_Click;

            btnShowQr = CreateButton("📱 QR Kodu Göster", 185, Color.FromArgb(0, 100, 180));
            btnShowQr.Click += BtnShowQr_Click;

            btnDelete = CreateButton("🗑️ Sil", 375, Color.FromArgb(200, 50, 50));
            btnDelete.Click += BtnDelete_Click;

            btnRefresh = CreateButton("🔄 Yenile", 515, Color.FromArgb(100, 100, 100));
            btnRefresh.Click += (s, e) => LoadMeetings();

            this.Controls.AddRange(new Control[]
            {
                lblTitle, dgv, btnAdd, btnShowQr, btnDelete, btnRefresh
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

        private void LoadMeetings()
        {
            _meetings = DatabaseHelper.GetAllMeetings();

            var table = new System.Data.DataTable();
            table.Columns.Add("Id");
            table.Columns.Add("Toplantı Adı");
            table.Columns.Add("Salon");
            table.Columns.Add("Başlangıç");
            table.Columns.Add("Bitiş");
            table.Columns.Add("Durum");

            foreach (var m in _meetings)
            {
                table.Rows.Add(
                    m.Id,
                    m.Title,
                    m.SalonName,
                    m.MeetingDate.ToString("dd.MM.yyyy HH:mm"),
                    m.EndTime.ToString("dd.MM.yyyy HH:mm"),
                    m.IsActive ? "✅ Aktif" : "❌ Pasif"
                );
            }

            dgv.DataSource = table;

            if (dgv.Columns.Contains("Id"))
                dgv.Columns["Id"].Visible = false;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var form = new AddMeetingForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadMeetings();
                MessageBox.Show("Toplantı başarıyla oluşturuldu!",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnShowQr_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen QR kodunu görmek istediğiniz toplantıyı seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
            var meeting = _meetings.Find(m => m.Id == id);

            var qrForm = new QrDisplayForm(meeting);
            qrForm.ShowDialog();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz toplantıyı seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
            string title = dgv.SelectedRows[0].Cells["Toplantı Adı"].Value.ToString();

            var confirm = MessageBox.Show(
                $"'{title}' toplantısını silmek istediğinizden emin misiniz?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                DatabaseHelper.DeleteMeeting(id);
            }
        }
    }
}