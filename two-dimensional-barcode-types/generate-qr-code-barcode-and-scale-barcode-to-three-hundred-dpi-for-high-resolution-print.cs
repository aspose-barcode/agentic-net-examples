// Title: Generate QR Code and set 300 DPI resolution
// Description: Demonstrates creating a QR Code barcode and scaling it to 300 DPI for high‑resolution printing.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showing how to use BarcodeGenerator with EncodeTypes.QR, configure barcode dimensions and image resolution, and save the result as a PNG. Developers often need to produce high‑quality barcodes for print media, requiring control over DPI and size. The key API classes are BarcodeGenerator, EncodeTypes, and BarCodeImageFormat.
// Prompt: Generate QR Code barcode and scale barcode to three hundred DPI for high‑resolution print.
// Tags: qr code, barcode generation, resolution, dpi, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR Code barcode and saves it as a 300 DPI PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the generated PNG file.
        string outputPath = Path.Combine(outputDir, "qr_300dpi.png");

        // Create a BarcodeGenerator for a QR Code with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            // Set the X dimension (module size) in millimeters.
            generator.Parameters.Barcode.XDimension.Millimeters = 1;

            // Set the image resolution to 300 DPI for high‑resolution output.
            generator.Parameters.Resolution = 300f;

            // Save the barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}