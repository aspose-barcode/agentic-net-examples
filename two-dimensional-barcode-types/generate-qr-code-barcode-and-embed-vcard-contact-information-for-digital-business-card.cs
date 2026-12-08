// Title: Generate QR Code with Embedded vCard for Digital Business Card
// Description: Creates a QR Code barcode that contains a vCard contact and saves it as a PNG image.
// Category-Description: This example demonstrates how to use Aspose.BarCode to generate QR Code barcodes with embedded vCard data, a common requirement for digital business cards. It showcases the BarcodeGenerator class, QR code parameters (error correction, encoding mode, ECI encoding), and image export via BarCodeImageFormat. Developers working with contact sharing, mobile scanning, or any scenario needing QR‑encoded vCard information will find this pattern useful.
// Prompt: Generate QR Code barcode and embed vCard contact information for digital business card.
// Tags: qr code, vcard, barcode generation, aspose.barcode, png, digital business card

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a QR Code that encodes a vCard and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds a vCard string, configures QR Code settings,
    /// generates the barcode, and writes the image to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Define the vCard content to be encoded in the QR Code.
        string vCard = "BEGIN:VCARD\nVERSION:3.0\nN:Doe;John;;;\nFN:John Doe\nORG:Example Company\nTITLE:Software Engineer\nTEL;TYPE=WORK,VOICE:+1-111-555-0100\nEMAIL:john.doe@example.com\nEND:VCARD";

        // Prepare an output directory inside the system's temporary folder.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG image.
        string outputPath = Path.Combine(outputDir, "vcard_qr.png");

        // Create a BarcodeGenerator for QR encoding with the vCard data.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, vCard))
        {
            // Set high error correction level to improve scan reliability.
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;

            // Use ECI encoding mode to support UTF‑8 characters.
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.ECI;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Define the module size (X dimension) of the QR Code.
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Save the generated QR Code as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR Code image has been saved.
        Console.WriteLine($"QR Code saved to: {outputPath}");
    }
}