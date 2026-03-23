using MeetingApp.Data;
using MeetingApp.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MeetingApp.Forms
{
    public class MeetingListForm : Form
    {
        private readonly User _user;
        private DataGridView dgv;
        private Button btnApply, btnRefresh;
        private List<Meeting> _meetings;
        private MonthCalendar calendar;
        private DateTime _selectedDate = DateTime.Today;

        public MeetingListForm(User user)
        {
            _user = user;
            this.Text = "📅 Toplantılar";
            this.Size = new Size(1000, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            BuildUI();
            LoadMeetings();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "Toplantı Takvimi",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(15, 15),
                Size = new Size(300, 35)
            };

            // Sol taraf — Takvim
            var lblCal = new Label
            {
                Text = "📅 Tarih Seçin:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(15, 60),
                Size = new Size(200, 25)
            };

            calendar = new MonthCalendar
            {
                Location = new Point(15, 90),
                MaxSelectionCount = 1,
                MinDate = DateTime.Today,
                Font = new Font("Segoe UI", 9)
            };
            calendar.DateChanged += Calendar_DateChanged;

            // Sağ taraf — Toplantı listesi
            var lblList = new Label
            {
                Text = "📋 Seçilen Tarihteki Toplantılar:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(250, 60),
                Size = new Size(300, 25)
            };

            dgv = new DataGridView
            {
                Location = new Point(250, 90),
                Size = new Size(720, 420),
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

            btnApply = new Button
            {
                Text = "✅ Başvur",
                Location = new Point(250, 530),
                Size = new Size(160, 45),
                BackColor = Color.FromArgb(0, 150, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11),
                Cursor = Cursors.Hand
            };
            btnApply.FlatAppearance.BorderSize = 0;
            btnApply.Click += BtnApply_Click;

            btnRefresh = new Button
            {
                Text = "🔄 Yenile",
                Location = new Point(425, 530),
                Size = new Size(130, 45),
                BackColor = Color.FromArgb(100, 100, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11),
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadMeetings();

            this.Controls.AddRange(new Control[]
            {
                lblTitle, lblCal, calendar,
                lblList, dgv, btnApply, btnRefresh
            });
        }

        private void Calendar_DateChanged(object sender, DateRangeEventArgs e)
        {
            _selectedDate = e.Start.Date;
            LoadMeetings();
        }

        private void LoadMeetings()
        {
            _meetings = DatabaseHelper.GetAllMeetings();

            // Seçilen tarihe göre filtrele
            var filtered = _meetings.FindAll(m =>
                m.MeetingDate.Date == _selectedDate);

            var table = new System.Data.DataTable();
            table.Columns.Add("Id");
            table.Columns.Add("Toplantı Adı");
            table.Columns.Add("Salon");
            table.Columns.Add("Başlangıç");
            table.Columns.Add("Bitiş");
            table.Columns.Add("Başvuru Durumu");

            foreach (var m in filtered)
            {
                bool applied = DatabaseHelper.HasUserApplied(m.Id, _user.Id);
                table.Rows.Add(
                    m.Id,
                    m.Title,
                    m.SalonName,
                    m.MeetingDate.ToString("HH:mm"),
                    m.EndTime.ToString("HH:mm"),
                    applied ? "📨 Başvuruldu" : "➕ Başvur"
                );
            }

            dgv.DataSource = table;

            if (dgv.Columns.Contains("Id"))
                dgv.Columns["Id"].Visible = false;

            if (filtered.Count == 0)
            {
                var table2 = new System.Data.DataTable();
                table2.Columns.Add("Bilgi");
                table2.Rows.Add("Bu tarihte toplantı bulunmuyor.");
                dgv.DataSource = table2;
            }
        }

        private void BtnApply_Click(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen başvurmak istediğiniz toplantıyı seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Bilgi sütunu varsa (toplantı yok mesajı) işlem yapma
            if (!dgv.Columns.Contains("Id"))
            {
                MessageBox.Show("Bu tarihte başvurulacak toplantı yok.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int meetingId = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);

            // Daha önce başvurmuş mu?
            if (DatabaseHelper.HasUserApplied(meetingId, _user.Id))
            {
                MessageBox.Show("Bu toplantıya zaten başvurdunuz.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                "Bu toplantıya başvurmak istediğinizden emin misiniz?\n" +
                "Başvurunuz admin onayına gönderilecektir.",
                "Başvuru Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                DatabaseHelper.AddApplication(meetingId, _user.Id);
                MessageBox.Show(
                    "Başvurunuz alındı! Admin onayından sonra email ile bilgilendirileceksiniz.",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMeetings();
            }
        }
    }
}