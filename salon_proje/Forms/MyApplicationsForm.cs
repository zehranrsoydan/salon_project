using MeetingApp.Data;
using MeetingApp.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MeetingApp.Forms
{
    public class MyApplicationsForm : Form
    {
        private readonly User _user;
        private DataGridView dgv;

        public MyApplicationsForm(User user)
        {
            _user = user;
            this.Text = "📋 Başvurularım";
            this.Size = new Size(850, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            BuildUI();
            LoadApplications();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "Toplantı Başvurularım",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(15, 15),
                Size = new Size(400, 35)
            };

            dgv = new DataGridView
            {
                Location = new Point(15, 60),
                Size = new Size(805, 420),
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

            var btnRefresh = new Button
            {
                Text = "🔄 Yenile",
                Location = new Point(15, 495),
                Size = new Size(130, 42),
                BackColor = Color.FromArgb(100, 100, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadApplications();

            this.Controls.AddRange(new Control[]
            {
                lblTitle, dgv, btnRefresh
            });
        }

        private void LoadApplications()
        {
            var allApps = DatabaseHelper.GetAllApplications();
            var myApps = allApps.FindAll(a => a.UserId == _user.Id);

            var table = new System.Data.DataTable();
            table.Columns.Add("Toplantı");
            table.Columns.Add("Başvuru Tarihi");
            table.Columns.Add("Durum");
            table.Columns.Add("Giriş Saati");
            table.Columns.Add("Çıkış Saati");

            foreach (var a in myApps)
            {
                string status = a.Status switch
                {
                    ApplicationStatus.Pending => "⏳ Onay Bekliyor",
                    ApplicationStatus.Approved => "✅ Onaylandı",
                    ApplicationStatus.Rejected => "❌ Reddedildi",
                    _ => "-"
                };

                if (a.IsLateRejected) status = "⛔ Geç Giriş - Reddedildi";
                if (a.IsEarlyLeaver) status = "⚠️ Erken Çıkış";

                table.Rows.Add(
                    a.MeetingTitle,
                    a.AppliedAt.ToString("dd.MM.yyyy HH:mm"),
                    status,
                    a.CheckInTime?.ToString("HH:mm") ?? "-",
                    a.CheckOutTime?.ToString("HH:mm") ?? "-"
                );
            }

            dgv.DataSource = table;
        }
    }
}