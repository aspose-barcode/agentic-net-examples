// Title: Embed Generated Barcode Image into Email Body Using MIME Multipart
// Description: Demonstrates generating a Code128 barcode, embedding it as an inline image in an HTML email using MIME multipart, and constructing the MailMessage.
// Category-Description: This example belongs to the Aspose.BarCode generation and email integration category. It showcases the use of BarcodeGenerator, BarCodeImageFormat, and related Aspose.Drawing classes to create barcode images, then combines them with System.Net.Mail classes (MailMessage, AlternateView, LinkedResource) to embed the image in a MIME multipart email. Developers often need to programmatically attach barcodes to emails for invoices, shipping labels, or verification purposes.
// Prompt: Provide example showing how to embed generated barcode into an email body using MIME multipart.
// Tags: barcode symbology, generation, email, mime, multipart, html, aspose.barcode, aspose.drawing, csharp

using System;
using System.IO;
using System.Net.Mail;
using System.Net.Mime;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to generate a barcode image and embed it into an HTML email body using MIME multipart.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a Code128 barcode, creates an email with an HTML body,
    /// and embeds the barcode image as an inline resource referenced by Content-ID.
    /// </summary>
    static void Main()
    {
        // Generate the barcode image and store it in a memory stream.
        using (var barcodeStream = new MemoryStream())
        {
            // Configure the barcode generator for Code128 symbology with the desired data.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
            {
                // Set a high resolution for better image quality.
                generator.Parameters.Resolution = 300f;

                // Save the generated barcode as a PNG image into the memory stream.
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
            }

            // Reset the stream position to the beginning before reading.
            barcodeStream.Position = 0;

            // Create a new email message.
            using (var message = new MailMessage())
            {
                // Set sender and recipient addresses.
                message.From = new MailAddress("sender@example.com");
                message.To.Add("recipient@example.com");
                message.Subject = "Barcode Embedded Email";

                // Define the HTML body that references the embedded image via its Content-ID.
                string htmlBody = @"<html><body>
                                    <h2>Barcode Example</h2>
                                    <p>Below is the generated barcode:</p>
                                    <img src=""cid:BarcodeImage"" />
                                    </body></html>";

                // Create an alternate view for the HTML content.
                AlternateView htmlView = AlternateView.CreateAlternateViewFromString(
                    htmlBody,
                    null,
                    MediaTypeNames.Text.Html);

                // Create a linked resource for the barcode image using the memory stream.
                LinkedResource barcodeResource = new LinkedResource(barcodeStream, MediaTypeNames.Image.Png)
                {
                    ContentId = "BarcodeImage",               // Identifier used in the HTML img src.
                    TransferEncoding = TransferEncoding.Base64 // Encode the image for email transmission.
                };

                // Attach the linked resource to the HTML view.
                htmlView.LinkedResources.Add(barcodeResource);

                // Add the HTML view (with the embedded image) to the email message.
                message.AlternateViews.Add(htmlView);

                // Output a simple confirmation that the email has been constructed.
                Console.WriteLine("Email with embedded barcode has been constructed.");
            }
        }
    }
}