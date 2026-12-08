// Title: Generate QR Code with iCalendar Event for Appointment Scheduling
// Description: Demonstrates how to create a QR Code containing iCalendar data using Aspose.BarCode and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode QR Code generation category. It shows how to embed structured text such as iCalendar event details into a QR Code using the BarcodeGenerator class, configure encoding mode, error correction, and visual appearance. Developers creating appointment scheduling, calendar invites, or event‑sharing solutions often need to generate QR codes that encode calendar data for easy scanning by mobile devices.
// Prompt: Generate QR Code barcode and embed calendar event details for appointment scheduling.
// Tags: qr code, icalendar, barcode generation, aspose.barcode, png output, encoding, appointment scheduling

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a QR Code containing iCalendar event information
/// and saves it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Builds iCalendar text, configures the QR Code generator, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Build iCalendar event details
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("BEGIN:VCALENDAR");
        sb.AppendLine("VERSION:2.0");
        sb.AppendLine("BEGIN:VEVENT");
        sb.AppendLine("SUMMARY:Project Meeting");
        sb.AppendLine("DTSTART:20231204T090000Z");
        sb.AppendLine("DTEND:20231204T100000Z");
        sb.AppendLine("LOCATION:Conference Room");
        sb.AppendLine("DESCRIPTION:Discuss project milestones and next steps.");
        sb.AppendLine("END:VEVENT");
        sb.AppendLine("END:VCALENDAR");
        string iCalText = sb.ToString();

        // Determine output file path (current directory)
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AppointmentQRCode.png");

        // Create QR Code generator with iCalendar payload
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, iCalText))
        {
            // Use UTF-8 encoding (ECI) for Unicode support
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Set medium error correction level (Level M)
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Adjust visual appearance: module size and colors
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;

            // Save the generated QR Code as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"QR Code saved to: {outputPath}");
    }
}