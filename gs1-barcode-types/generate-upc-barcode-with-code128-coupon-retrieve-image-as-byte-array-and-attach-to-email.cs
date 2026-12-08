// Title: Generate UPC‑A barcode with Code128 coupon and attach to email
// Description: Demonstrates creating a UPC‑A barcode that includes a GS1 Code128 coupon, converting it to a PNG byte array, and adding it as an attachment to an email message.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use BarcodeGenerator with EncodeTypes.UpcaGs1Code128Coupon, configure barcode parameters, export the image via BarCodeImageFormat, and integrate the result into .NET email workflows. Developers often need to embed barcodes in communications, requiring image byte handling and attachment creation.
// Prompt: Generate a UPC‑A barcode with a Code128 coupon, retrieve image as byte array, and attach to email.
// Tags: upc-a, code128, coupon, barcode, generation, image, png, email, attachment, aspose.barcode, aspose.drawing

using System;
using System.IO;
using System.Net.Mail;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a UPC‑A barcode with an embedded Code128 coupon,
/// converting it to a PNG byte array, and preparing an email with the barcode as an attachment.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, creates the email message,
    /// and writes a confirmation to the console.
    /// </summary>
    static void Main()
    {
        // Define a sample UPC‑A code that includes a GS1 Code128 coupon (AI 8102 with a short offer code)
        string codeText = "123456789012(8102)03";

        // Generate the barcode and capture the PNG image in a byte array
        byte[] barcodeBytes;
        using (var generator = new BarcodeGenerator(EncodeTypes.UpcaGs1Code128Coupon, codeText))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the barcode image to a memory stream in PNG format
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                barcodeBytes = ms.ToArray(); // Convert the stream to a byte array
            }
        }

        // Build an email message and attach the generated barcode image
        using (var message = new MailMessage())
        {
            message.From = new MailAddress("sender@example.com");
            message.To.Add("recipient@example.com");
            message.Subject = "UPC‑A Barcode with Code128 Coupon";
            message.Body = "Please find the generated barcode attached.";

            // Create a memory stream from the barcode byte array for the attachment
            using (var attachmentStream = new MemoryStream(barcodeBytes))
            {
                attachmentStream.Position = 0; // Ensure the stream is positioned at the start

                // Create the attachment with appropriate MIME type
                using (var attachment = new Attachment(attachmentStream, "barcode.png", "image/png"))
                {
                    message.Attachments.Add(attachment);

                    // Note: Actual sending is omitted; configure SmtpClient as needed.
                    Console.WriteLine("Email prepared with barcode attachment (size: {0} bytes).", barcodeBytes.Length);
                }
            }
        }
    }
}