using MeetingApp.Data;
using MeetingApp.Models;
using MeetingApp.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MeetingApp.Forms
{
    public class AddMeetingForm : Form
    {
        private TextBox txtTitle;
        private ComboBox cmbSalon;
        private DateTimePicker dtpDate, dtpStartTime, dtpEndTime;
        private Button btnSave, btnCancel;
        private List<Salon> _salons;

        public AddMeetingForm()
        {
            this.Text = "➕ Yeni Toplantı Oluştur";
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            BuildUI();
            LoadSalons();
        }

        private void BuildUI()
        {
            var lblTitle = new Label
            {
                Text = "Yeni Toplantı Bilgileri",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(440, 30)
            };

            // Toplantı Adı
            AddLabel("Toplantı Adı:", 75);
            txtTitle = new TextBox
            {
                Location = new Point(160, 75),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Salon Seçimi
            AddLabel("Salon:", 130);
            cmbSalon = new ComboBox
            {
                Location = new Point(160, 130),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Tarih
            AddLabel("Tarih:", 185);
            dtpDate = new DateTimePicker
            {
                Location = new Point(160, 185),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today
            };

            // Başlangıç Saati
            AddLabel("Başlangıç Saati:", 240);
            dtpStartTime = new DateTimePicker
            {
                Location = new Point(160, 240),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true
            };

            // Bitiş Saati
            AddLabel("Bitiş Saati:", 295);
            dtpEndTime = new DateTimePicker
            {
                Location = new Point(160, 295),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Value = DateTime.Now.AddHours(1)
            };

            btnSave = new Button
            {
                Text = "💾 Kaydet",
                Location = new Point(60, 370),
                Size = new Size(150, 45),
                BackColor = Color.FromArgb(0, 150, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "❌ İptal",
                Location = new Point(230, 370),
                Size = new Size(150, 45),
                BackColor = Color.FromArgb(200, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11),
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            this.Controls.AddRange(new Control[]
            {
                lblTitle, txtTitle, cmbSalon, dtpDate,
                dtpStartTime, dtpEndTime, btnSave, btnCancel
            });
        }

        private void AddLabel(string text, int y)
        {
            var lbl = new Label
            {
                Text = text,
                Location = new Point(20, y + 3),
                Size = new Size(135, 25),
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lbl);
        }

        private void LoadSalons()
        {
            _salons = DatabaseHelper.GetAllSalons();
            cmbSalon.Items.Clear();
            foreach (var s in _salons)
                cmbSalon.Items.Add(s.Name);

            if (cmbSalon.Items.Count > 0)
                cmbSalon.SelectedIndex = 0;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Toplantı adı boş olamaz.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbSalon.SelectedIndex < 0)
            {
                MessageBox.Show("Lütfen bir salon seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tarih + saat birleştir
            var selectedDate = dtpDate.Value.Date;
            var startTime = selectedDate
                .AddHours(dtpStartTime.Value.Hour)
                .AddMinutes(dtpStartTime.Value.Minute);
            var endTime = selectedDate
                .AddHours(dtpEndTime.Value.Hour)
                .AddMinutes(dtpEndTime.Value.Minute);

            if (endTime <= startTime)
            {
                MessageBox.Show("Bitiş saati başlangıç saatinden sonra olmalıdır.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var salon = _salons[cmbSalon.SelectedIndex];

            var meeting = new Meeting
            {
                Title = txtTitle.Text.Trim(),
                SalonId = salon.Id,
                MeetingDate = startTime,
                EndTime = endTime,
                QrToken = QrService.GenerateToken(),
                IsActive = true
            };

            DatabaseHelper.AddMeeting(meeting);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}