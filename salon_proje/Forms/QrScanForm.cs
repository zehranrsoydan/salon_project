using AForge.Video;
using AForge.Video.DirectShow;
using MeetingApp.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;

namespace MeetingApp.Forms
{
    public partial class QrScanForm : Form
    {
        private FilterInfoCollection _cameras;
        private VideoCaptureDevice _camera;
        private PictureBox pictureBox;
        private Label lblStatus;
        private ComboBox cmbScanType; // Giriş mi Çıkış mı
        private string _lastScannedToken = "";
        private DateTime _lastScanTime = DateTime.MinValue;

        public QrScanForm()
        {
            this.Text = "QR Kod Tarayıcı";
            this.Size = new Size(700, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormClosing += QrScanForm_FormClosing;
            BuildUI();
            StartCamera();
        }

        private void BuildUI()
        {
            var lblType = new Label
            {
                Text = "Tarama Türü:",
                Location = new Point(10, 15),
                Size = new Size(100, 25),
                Font = new Font("Segoe UI", 10)
            };

            cmbScanType = new ComboBox
            {
                Location = new Point(115, 12),
                Size = new Size(150, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbScanType.Items.AddRange(new[] { "Giriş (Check-In)", "Çıkış (Check-Out)" });
            cmbScanType.SelectedIndex = 0;

            pictureBox = new PictureBox
            {
                Location = new Point(10, 55),
                Size = new Size(660, 440),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Black
            };

            lblStatus = new Label
            {
                Text = "📷 Kamera bekleniyor...",
                Location = new Point(10, 510),
                Size = new Size(660, 60),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightYellow
            };

            this.Controls.AddRange(new Control[] {
                lblType, cmbScanType, pictureBox, lblStatus
            });
        }

        private void StartCamera()
        {
            _cameras = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            if (_cameras.Count == 0)
            {
                lblStatus.Text = "❌ Kamera bulunamadı!";
                return;
            }

            _camera = new VideoCaptureDevice(_cameras[0].MonikerString);
            _camera.NewFrame += Camera_NewFrame;
            _camera.Start();
        }

        private void Camera_NewFrame(object sender, NewFrameEventArgs e)
        {
            var bitmap = (Bitmap)e.Frame.Clone();

            try
            {
                var reader = new BarcodeReaderGeneric();
                reader.AutoRotate = true;
                reader.Options = new DecodingOptions
                {
                    TryHarder = true,
                    PossibleFormats = new List<BarcodeFormat> { BarcodeFormat.QR_CODE }
                };

                // Bitmap'i manuel olarak RGB byte dizisine çevir
                var data = bitmap.LockBits(
                    new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                    System.Drawing.Imaging.ImageLockMode.ReadOnly,
                    System.Drawing.Imaging.PixelFormat.Format32bppRgb);

                var bytes = new byte[data.Stride * bitmap.Height];
                System.Runtime.InteropServices.Marshal.Copy(data.Scan0, bytes, 0, bytes.Length);
                bitmap.UnlockBits(data);

                var source = new RGBLuminanceSource(bytes, bitmap.Width, bitmap.Height,
                    RGBLuminanceSource.BitmapFormat.BGR32);

                var result = reader.Decode(source);

                if (result != null)
                {
                    string token = result.Text;

                    if (token != _lastScannedToken ||
                        (DateTime.Now - _lastScanTime).TotalSeconds > 3)
                    {
                        _lastScannedToken = token;
                        _lastScanTime = DateTime.Now;

                        this.Invoke(() =>
                        {
                            bool isCheckIn = cmbScanType.SelectedIndex == 0;
                            ProcessQr(token, isCheckIn);
                        });
                    }
                }
            }
            catch { }

            this.Invoke(() =>
            {
                pictureBox.Image?.Dispose();
                pictureBox.Image = bitmap;
            });
        }

        private void ProcessQr(string token, bool isCheckIn)
        {
            using var conn = DatabaseHelper.GetConnection();

            // Token'a ait toplantıyı bul
            string meetingSql = "SELECT * FROM Meetings WHERE QrToken=@token AND IsActive=1";
            using var meetingCmd = new SQLiteCommand(meetingSql, conn);
            meetingCmd.Parameters.AddWithValue("@token", token);
            using var mReader = meetingCmd.ExecuteReader();

            if (!mReader.Read())
            {
                SetStatus("❌ Geçersiz QR Kod!", Color.Red);
                return;
            }

            int meetingId = Convert.ToInt32(mReader["Id"]);
            DateTime meetingDate = DateTime.Parse(mReader["MeetingDate"].ToString());
            DateTime endTime = DateTime.Parse(mReader["EndTime"].ToString());
            mReader.Close();

            // Kullanıcı girişi sor (onaylı katılımcı listesinden seç)
            var participantForm = new SelectParticipantForm(meetingId);
            if (participantForm.ShowDialog() != DialogResult.OK) return;

            int userId = participantForm.SelectedUserId;

            // Başvuruyu kontrol et
            string appSql = @"SELECT * FROM MeetingApplications 
                               WHERE MeetingId=@mid AND UserId=@uid 
                               AND Status=1"; // 1 = Approved
            using var appCmd = new SQLiteCommand(appSql, conn);
            appCmd.Parameters.AddWithValue("@mid", meetingId);
            appCmd.Parameters.AddWithValue("@uid", userId);
            using var aReader = appCmd.ExecuteReader();

            if (!aReader.Read())
            {
                SetStatus("❌ Onaylı başvurunuz bulunamadı!", Color.Red);
                return;
            }

            int appId = Convert.ToInt32(aReader["Id"]);
            var checkInTime = aReader["CheckInTime"] == DBNull.Value
                ? (DateTime?)null
                : DateTime.Parse(aReader["CheckInTime"].ToString());
            aReader.Close();

            if (isCheckIn)
            {
                // GİRİŞ: 15 dakika geç kalma kontrolü
                DateTime deadline = meetingDate.AddMinutes(15);
                if (DateTime.Now > deadline)
                {
                    // Geç girişi kaydet
                    using var updateCmd = new SQLiteCommand(
                        "UPDATE MeetingApplications SET IsLateRejected=1 WHERE Id=@id", conn);
                    updateCmd.Parameters.AddWithValue("@id", appId);
                    updateCmd.ExecuteNonQuery();

                    SetStatus("⛔ 15 dakika geçti! Girişiniz reddedildi.", Color.DarkRed);
                    return;
                }

                using var checkInCmd = new SQLiteCommand(
                    "UPDATE MeetingApplications SET CheckInTime=@t WHERE Id=@id", conn);
                checkInCmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("s"));
                checkInCmd.Parameters.AddWithValue("@id", appId);
                checkInCmd.ExecuteNonQuery();
                SetStatus("✅ Giriş kaydedildi! Hoş geldiniz.", Color.Green);
            }
            else
            {
                // ÇIKIŞ: En erken 30 dakika sonra kontrolü
                if (checkInTime == null)
                {
                    SetStatus("❌ Giriş kaydınız bulunmuyor!", Color.Red);
                    return;
                }

                DateTime minCheckout = meetingDate.AddMinutes(30);
                bool isEarlyLeave = DateTime.Now < minCheckout;

                using var checkOutCmd = new SQLiteCommand(@"
                    UPDATE MeetingApplications 
                    SET CheckOutTime=@t, IsEarlyLeaver=@el 
                    WHERE Id=@id", conn);
                checkOutCmd.Parameters.AddWithValue("@t", DateTime.Now.ToString("s"));
                checkOutCmd.Parameters.AddWithValue("@el", isEarlyLeave ? 1 : 0);
                checkOutCmd.Parameters.AddWithValue("@id", appId);
                checkOutCmd.ExecuteNonQuery();

                if (isEarlyLeave)
                {
                    // Kullanıcıyı erken çıkış yapan olarak işaretle
                    using var banCmd = new SQLiteCommand(
                        "UPDATE Users SET IsEarlyLeaver=1 WHERE Id=@id", conn);
                    banCmd.Parameters.AddWithValue("@id", userId);
                    banCmd.ExecuteNonQuery();

                    SetStatus("⚠️ Erken çıkış! Bir daha başvuru YAPAMAZSINIZ.",
                        Color.OrangeRed);
                }
                else
                {
                    SetStatus("👋 Çıkışınız kaydedildi. Güle güle!", Color.Green);
                }
            }
        }

        private void SetStatus(string text, Color color)
        {
            lblStatus.Text = text;
            lblStatus.BackColor = color == Color.Green
                ? Color.LightGreen : Color.LightCoral;
            lblStatus.ForeColor = color;
        }

        private void InitializeComponent()
        {

        }

        private void QrScanForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _camera?.SignalToStop();
            _camera?.WaitForStop();
        }
    }
}