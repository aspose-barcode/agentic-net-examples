// Title: Micro PDF417 barcode generation with Code128 emulation
// Description: Demonstrates how to enable Code128 emulation for a Micro PDF417 barcode, set the data, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Micro PDF417 symbology and advanced options such as Code128 emulation. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create high‑density barcodes for packaging or document tracking. Developers often need to configure dimensions, enable emulation features, and export images for integration into applications.
// Prompt: Enable Code128 emulation for Micro PDF417, provide appropriate Code128 text, generate barcode, and save PNG.
// Tags: micro pdf417, code128 emulation, barcode generation, png output, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Micro PDF417 barcode with Code128 emulation and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures the barcode generator,
    /// enables Code128 emulation, and writes the barcode image to disk.
    /// </summary>
    static void Main(string[] args)
    {
        // Determine a temporary folder for the output image.
        string outputDir = Path.Combine(Path.GetTempPath(), "MicroPdf417Demo");
        // Ensure the directory exists.
        Directory.CreateDirectory(outputDir);
        // Build the full file path for the PNG image.
        string outputPath = Path.Combine(outputDir, "MicroPdf417_Code128Emulation.png");

        // Initialize the generator with MicroPdf417 symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.MicroPdf417, "123456789012345678"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            // Enable Code128 emulation within the MicroPdf417 barcode.
            generator.Parameters.Barcode.Pdf417.IsCode128Emulation = true;
            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved.
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}