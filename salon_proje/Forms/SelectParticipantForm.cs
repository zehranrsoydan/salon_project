using MeetingApp.Data;
using System.Data.SQLite;
using System.Windows.Forms;
using System.Drawing;

namespace MeetingApp.Forms
{
    public class SelectParticipantForm : Form
    {
        public int SelectedUserId { get; private set; }
        private ListBox lstUsers;
        private Button btnOk;
        private List<(int Id, string Name)> _participants;

        public SelectParticipantForm(int meetingId)
        {
            this.Text = "Katılımcı Seç";
            this.Size = new Size(400, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var lbl = new Label
            {
                Text = "QR okutulan kişiyi seçin:",
                Location = new Point(10, 10),
                Size = new Size(360, 25),
                Font = new Font("Segoe UI", 10)
            };

            lstUsers = new ListBox
            {
                Location = new Point(10, 40),
                Size = new Size(360, 310),
                Font = new Font("Segoe UI", 10)
            };

            btnOk = new Button
            {
                Text = "Seç",
                Location = new Point(140, 365),
                Size = new Size(120, 40),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK
            };
            btnOk.Click += BtnOk_Click;

            this.Controls.AddRange(new Control[] { lbl, lstUsers, btnOk });

            LoadParticipants(meetingId);
        }

        private void LoadParticipants(int meetingId)
        {
            _participants = new List<(int, string)>();

            using var conn = DatabaseHelper.GetConnection();
            string sql = @"
                SELECT u.Id, u.FullName 
                FROM MeetingApplications ma
                JOIN Users u ON ma.UserId = u.Id
                WHERE ma.MeetingId = @mid AND ma.Status = 1"; // Approved

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@mid", meetingId);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int id = Convert.ToInt32(reader["Id"]);
                string name = reader["FullName"].ToString();
                _participants.Add((id, name));
                lstUsers.Items.Add(name);
            }

            if (lstUsers.Items.Count == 0)
                lstUsers.Items.Add("(Onaylı katılımcı bulunamadı)");
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (lstUsers.SelectedIndex < 0 ||
                _participants.Count == 0)
            {
                MessageBox.Show("Lütfen bir kişi seçin.");
                this.DialogResult = DialogResult.None;
                return;
            }

            SelectedUserId = _participants[lstUsers.SelectedIndex].Id;
        }
    }
}