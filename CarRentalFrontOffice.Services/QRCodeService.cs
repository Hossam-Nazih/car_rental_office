using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
using QRCoder;

namespace CarRentalFrontOffice.Services
{
    public class QRCodeService : IQRCodeService
    {
        public async Task<string> GenerateQRCodeAsync(string content)
        {
            return await Task.Run(() =>
            {
                using var qrGenerator = new QRCodeGenerator();
                var qrCodeData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
                using var qrCode = new QRCode(qrCodeData);
                using var qrCodeImage = qrCode.GetGraphic(20);
                
                using var memoryStream = new MemoryStream();
                qrCodeImage.Save(memoryStream, ImageFormat.Png);
                var imageBytes = memoryStream.ToArray();
                
                return Convert.ToBase64String(imageBytes);
            });
        }
    }
}