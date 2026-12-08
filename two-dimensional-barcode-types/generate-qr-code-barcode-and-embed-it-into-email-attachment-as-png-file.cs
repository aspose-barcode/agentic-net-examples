// Title: Generate QR Code and embed as PNG email attachment
// Description: Demonstrates creating a QR Code barcode with Aspose.BarCode, saving it to a PNG stream, and attaching it to an email message.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and image handling category. It shows how to use BarcodeGenerator with EncodeTypes.QR, configure QR parameters, export the barcode as PNG via BarCodeImageFormat, and integrate the resulting image into a System.Net.Mail.MailMessage as an attachment. Developers working on automated reporting, notifications, or document workflows often need to generate barcodes on the fly and embed them in email communications.
// Prompt: Generate QR Code barcode and embed it into an email attachment as PNG file.
// Tags: qr code, barcode generation, png, email attachment, aspose.barcode, system.net.mail

using System;
using System.IO;
using System.Net.Mail;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR Code barcode, saves it as a PNG image in memory,
/// and attaches the image to an email message.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Initialize the barcode generator for QR Code with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
        {
            // Optional: set the QR Code error correction level to Medium.
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Save the generated barcode to a memory stream in PNG format.
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0; // Reset stream position for reading.

                // Create an email message and attach the QR code image.
                using (var message = new MailMessage())
                {
                    message.From = new MailAddress("sender@example.com");
                    message.To.Add("recipient@example.com");
                    message.Subject = "QR Code Attachment";
                    message.Body = "Please find the QR code attached.";

                    // Create the attachment from the memory stream.
                    var attachment = new Attachment(ms, "qr.png", "image/png");
                    message.Attachments.Add(attachment);

                    // Indicate that the email has been prepared.
                    Console.WriteLine("Email prepared with QR code attachment.");
                }
            }
        }
    }
}