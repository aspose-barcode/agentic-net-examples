// Title: Generate Code128 Barcode Image with 96 DPI Resolution
// Description: Demonstrates how to set the barcode image resolution to 96 DPI and save it as a PNG for web preview.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to create barcode images. Typical scenarios include generating barcodes for e‑commerce sites, inventory systems, or any web application that requires a standard‑resolution image for display. Developers often need to control resolution, format, and encoding to meet UI and performance requirements.
// Prompt: Set barcode resolution to 96 DPI for standard screen display, then render image for web preview.
// Tags: code128, barcode generation, resolution, png, aspnet, aspose.barcode, image rendering

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode image with a resolution of 96 DPI.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a temporary folder, generates the barcode, saves it as PNG, and outputs the file path.
    /// </summary>
    static void Main()
    {
        // Build a unique temporary directory for the output file.
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the full path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator with Code128 symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the image resolution to 96 DPI for standard screen display.
            generator.Parameters.Resolution = 96f;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine("Barcode image saved to: " + outputPath);
    }
}