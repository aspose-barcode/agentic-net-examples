// Title: Generate QR Code with Version 40 and Save as PNG
// Description: Demonstrates how to create a QR Code barcode using Aspose.BarCode, set its version to 40, and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and QRVersion classes to customize QR Code parameters. Typical use cases include generating high‑density QR codes for product labeling, marketing, or data encoding where a specific QR version is required. Developers often need to control QR version, error correction, and output format when integrating barcode creation into .NET applications.
// Prompt: Generate a QR Code barcode with version forty specified and save as PNG.
// Tags: qr code, barcode generation, version40, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR Code barcode with a specific version and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures the QR Code generator, and saves the image.
    /// </summary>
    static void Main()
    {
        // Determine the output directory path and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the PNG image
        string outPath = Path.Combine(outputDir, "QRCodeVersion40.png");

        // Initialize the barcode generator for QR Code with sample text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code"))
        {
            // Set the QR Code version to 40 (maximum data capacity)
            generator.Parameters.Barcode.QR.Version = QRVersion.Version40;

            // Save the generated barcode as a PNG file
            generator.Save(outPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved QR Code image
        Console.WriteLine($"QR Code saved to: {outPath}");
    }
}