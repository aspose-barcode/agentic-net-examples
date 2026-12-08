// Title: Generate Swiss Post Parcel barcode and attach to email
// Description: Demonstrates creating a Swiss Post Parcel barcode image and embedding it as an attachment in an email saved via SMTP pickup directory.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use BarcodeGenerator with EncodeTypes.SwissPostParcel, configure barcode dimensions, export to PNG, and integrate the image into a System.Net.Mail message. Typical use cases include automating postal barcode creation for shipping labels and attaching them to emails for downstream processing. Developers often need to combine barcode generation with email APIs to streamline logistics workflows.
// Prompt: Generate a postal barcode and embed it as an attachment in an email message using SMTP client.
// Tags: barcode generation, swisspostparcel, email attachment, smtp, png, aspose.barcode

using System;
using System.IO;
using System.Net.Mail;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Swiss Post Parcel barcode and attaching it to an email saved via SMTP pickup directory.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, saves it to a memory stream, builds an email with the barcode as an attachment, and stores the email in a pickup folder.
    /// </summary>
    static void Main()
    {
        // The text to encode in the postal barcode.
        string codeText = "RM999605013CH";

        // Initialize the barcode generator for Swiss Post Parcel symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, codeText))
        {
            // Set barcode visual parameters.
            generator.Parameters.Barcode.XDimension.Pixels = 2;   // Width of a single module.
            generator.Parameters.Barcode.BarHeight.Pixels = 40; // Height of the barcode bars.

            // Render the barcode to a memory stream in PNG format.
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0; // Reset stream position for reading.

                // Create the email message.
                using (var message = new MailMessage())
                {
                    message.From = new MailAddress("sender@example.com");
                    message.To.Add(new MailAddress("recipient@example.com"));
                    message.Subject = "Postal Barcode Attachment";
                    message.Body = "Please find the postal barcode attached.";

                    // Attach the barcode image.
                    var attachment = new Attachment(ms, "barcode.png", "image/png");
                    message.Attachments.Add(attachment);

                    // Define a temporary pickup directory for the SMTP client.
                    string pickupDir = Path.Combine(Path.GetTempPath(), "MailPickup");
                    Directory.CreateDirectory(pickupDir);

                    // Configure and use the SMTP client to save the email to the pickup folder.
                    using (var client = new SmtpClient())
                    {
                        client.DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory;
                        client.PickupDirectoryLocation = pickupDir;
                        try
                        {
                            client.Send(message);
                            Console.WriteLine($"Email saved to pickup directory: {pickupDir}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Failed to send email: {ex.Message}");
                        }
                    }
                }
            }
        }
    }
}