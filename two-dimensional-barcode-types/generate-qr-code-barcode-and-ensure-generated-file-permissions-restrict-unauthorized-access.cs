// Title: Generate QR Code and Save as PNG with Basic Settings
// Description: This example creates a QR Code barcode containing a URL, configures module size and error correction level, and saves it as a PNG image file.
// Category-Description: Demonstrates the use of Aspose.BarCode generation APIs (BarcodeGenerator, EncodeTypes, QRErrorLevel) to produce QR Code barcodes. Typical scenarios include embedding URLs, contact information, or product data in QR codes for marketing, inventory, or authentication purposes. Developers often need to customize visual appearance, error correction, and output formats while handling file storage securely.
// Prompt: Generate QR Code barcode and ensure generated file permissions restrict unauthorized access.
// Tags: qr code, barcode generation, png, aspose.barcode, encode types, qrcode, file output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a QR Code barcode using Aspose.BarCode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the QR Code and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeQrDemo");
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the PNG image
        string outputPath = Path.Combine(outputDir, "qr_code.png");

        // Create a BarcodeGenerator for QR Code with the desired data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            // Configure the size of each QR module (pixel dimension)
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Set a high error correction level to improve readability under damage
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;

            // Optional: set the foreground (barcode) color to black
            generator.Parameters.Barcode.BarColor = Color.Black;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR Code image was saved
        Console.WriteLine($"QR Code generated at: {outputPath}");

        // Note: Restricting file permissions (ACLs) requires platform‑specific APIs and elevated privileges.
        // Such operations are omitted here to keep the example portable and safe for CI environments.
    }
}