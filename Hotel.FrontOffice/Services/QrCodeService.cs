using System;
using QRCoder;

namespace Hotel.FrontOffice.Services
{
    public class QrCodeService
    {
        public byte[] GenererQrCode(string reference)
        {
            if (string.IsNullOrWhiteSpace(reference))
            {
                throw new ArgumentException(
                    "La référence est obligatoire.");
            }

            using var generateur =
                new QRCodeGenerator();

            using var donnees =
                generateur.CreateQrCode(
                    reference,
                    QRCodeGenerator.ECCLevel.Q);

            using var qrCode =
                new PngByteQRCode(donnees);

            return qrCode.GetGraphic(20);
        }

        public string GenererQrCodeBase64(
            string reference)
        {
            byte[] image = GenererQrCode(reference);

            return Convert.ToBase64String(image);
        }
    }
}