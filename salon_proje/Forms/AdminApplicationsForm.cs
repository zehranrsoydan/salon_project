using MeetingApp.Data;
using MeetingApp.Models;
using MeetingApp.Services;
using System.Data.SQLite;

namespace MeetingApp.Forms
{
    public partial class AdminApplicationsForm : Form
    {
        private DataGridView dgv;
        private Button btnApprove, btnReject, btnRefresh;
        private List<MeetingApplication> _applications;

        public AdminApplicationsForm()
        {
            this.Text = "Başvuru Yönetimi";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            BuildUI();
            LoadApplications();
        }

        private void BuildUI()
        {
            dgv = new DataGridView
            {
                Location = new Point(10, 10),
                Size = new Size(860, 480),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White
            };

            btnApprove = new Button
            {
                Text = "✅ Onayla",
                Location = new Point(10, 510),
                Size = new Size(120, 40),
                BackColor = Color.Green,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnApprove.Click += BtnApprove_Click;

            btnReject = new Button
            {
                Text = "❌ Reddet",
                Location = new Point(140, 510),
                Size = new Size(120, 40),
                BackColor = Color.Red,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnReject.Click += BtnReject_Click;

            btnRefresh = new Button
            {
                Text = "🔄 Yenile",
                Location = new Point(270, 510),
                Size = new Size(120, 40),
                FlatStyle = FlatStyle.Flat
            };
            btnRefresh.Click += (s, e) => LoadApplications();

            this.Controls.AddRange(new Control[] {
                dgv, btnApprove, btnReject, btnRefresh
            });
        }

        private void LoadApplications()
        {
            _applications = new List<MeetingApplication>();
            using var conn = DatabaseHelper.GetConnection();
            string sql = @"
                SELECT ma.Id, u.FullName, u.Email, m.Title, 
                       ma.Status, ma.AppliedAt
                FROM MeetingApplications ma
                JOIN Users u ON ma.UserId = u.Id
                JOIN Meetings m ON ma.MeetingId = m.Id
                ORDER BY ma.AppliedAt DESC";

            using var cmd = new SQLiteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            var table = new System.Data.DataTable();
            table.Columns.Add("Id");
            table.Columns.Add("Ad Soyad");
            table.Columns.Add("E-Posta");
            table.Columns.Add("Toplantı");
            table.Columns.Add("Durum");
            table.Columns.Add("Başvuru Tarihi");

            while (reader.Read())
            {
                var status = (ApplicationStatus)Convert.ToInt32(reader["Status"]);
                table.Rows.Add(
                    reader["Id"],
                    reader["FullName"],
                    reader["Email"],
                    reader["Title"],
                    status == ApplicationStatus.Pending ? "⏳ Bekliyor" :
                    status == ApplicationStatus.Approved ? "✅ Onaylandı" : "❌ Reddedildi",
                    DateTime.Parse(reader["AppliedAt"].ToString()).ToString("dd.MM.yyyy HH:mm")
                );

                _applications.Add(new MeetingApplication
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    UserEmail = reader["Email"].ToString(),
                    UserFullName = reader["FullName"].ToString(),
                    MeetingTitle = reader["Title"].ToString(),
                    Status = status
                });
            }
            dgv.DataSource = table;
        }

        private void BtnApprove_Click(object sender, EventArgs e)
        {
            UpdateApplication(ApplicationStatus.Approved);
        }

        private void BtnReject_Click(object sender, EventArgs e)
        {
            UpdateApplication(ApplicationStatus.Rejected);
        }

        private void UpdateApplication(ApplicationStatus newStatus)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir başvuru seçin.");
                return;
            }

            int id = Convert.ToInt32(dgv.SelectedRows[0].Cells["Id"].Value);
            var app = _applications.First(a => a.Id == id);

            using var conn = DatabaseHelper.GetConnection();
            using var cmd = new SQLiteCommand(
                "UPDATE MeetingApplications SET Status=@s WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@s", (int)newStatus);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            // Email gönder
            EmailService.SendApprovalEmail(
                app.UserEmail,
                app.UserFullName,
                app.MeetingTitle,
                newStatus == ApplicationStatus.Approved);

            MessageBox.Show("İşlem tamamlandı, email gönderildi.", "Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadApplications();
        }
    }
}