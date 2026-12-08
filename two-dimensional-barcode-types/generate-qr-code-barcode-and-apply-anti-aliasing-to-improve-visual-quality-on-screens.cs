// Title: Generate QR Code with Anti-Aliasing and Save as PNG
// Description: Demonstrates creating a QR Code barcode, enabling anti‑aliasing for smoother on‑screen display, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.QR to produce QR Code barcodes. It shows typical operations such as configuring rendering options (anti‑aliasing, resolution, X‑dimension) and exporting the result to common image formats. Developers working on web or mobile applications often need high‑quality, screen‑friendly QR codes for URLs, contact information, or app deep links.
// Prompt: Generate QR Code barcode and apply anti‑aliasing to improve visual quality on screens.
// Tags: qr code, barcode generation, anti-aliasing, png, aspose.barcode, encode types, image format

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a QR Code barcode, applies anti‑aliasing for better visual quality,
/// and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine a temporary file path for the generated PNG image.
        string outputPath = Path.Combine(Path.GetTempPath(), "QrAntiAlias.png");

        // Initialize the barcode generator for a QR Code containing the specified URL.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            // Enable anti‑aliasing to produce smoother edges when rendered on screens.
            generator.Parameters.UseAntiAlias = true;

            // Set a screen‑friendly resolution (dots per inch).
            generator.Parameters.Resolution = 96f;

            // Define the size of each QR module (pixel dimension).
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated QR Code as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the PNG file has been saved.
        Console.WriteLine($"QR Code saved to: {outputPath}");
    }
}