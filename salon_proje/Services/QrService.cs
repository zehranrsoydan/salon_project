using QRCoder;
using System.Drawing;

namespace MeetingApp.Services
{
    public static class QrService
    {
        // Toplantı oluşturulurken benzersiz token üret
        public static string GenerateToken()
        {
            return Guid.NewGuid().ToString("N"); // 32 karakterlik hex string
        }

        // Token'dan QR kod görseli üret → PictureBox'a koyulur
        public static Bitmap GenerateQrBitmap(string token)
        {
            using var generator = new QRCodeGenerator();
            var data = generator.CreateQrCode(token, QRCodeGenerator.ECCLevel.Q);
            var qrCode = new QRCode(data);
            return qrCode.GetGraphic(10); // 10px per module
        }

        // QR görselini dosyaya kaydet (opsiyonel - print için)
        public static void SaveQrToFile(string token, string filePath)
        {
            var bmp = GenerateQrBitmap(token);
            bmp.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
        }
    }
}