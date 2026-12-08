// Title: Generate QR Code with Embedded Geographic Coordinates
// Description: Demonstrates creating a QR Code that encodes a geo URI for location sharing and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator with QR symbology, configure error correction, module size, and colors, and embed custom data such as geographic coordinates. Developers often need to produce QR codes for sharing location information in mobile apps, marketing materials, or navigation systems.
// Prompt: Generate QR Code barcode and embed geographic coordinates for location sharing.
// Tags: qr code, geographic coordinates, location sharing, barcode generation, aspose.barcode, png output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a QR Code containing geographic coordinates and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the output directory, generates the QR Code, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Prepare output directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "LocationQR.png");

        // Geographic coordinates to embed (geo URI format)
        string codeText = "geo:37.7749,-122.4194";

        // Generate QR Code with the specified text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Set module (pixel) size for the QR code
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Use high error correction level to improve readability after damage
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;

            // Optional: set foreground (barcode) and background colors
            generator.Parameters.Barcode.BarColor = Color.Black;
            generator.Parameters.BackColor = Color.White;

            // Save the generated QR code as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"QR code with geographic coordinates saved to: {outputPath}");
    }
}