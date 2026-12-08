// Title: Generate high‑resolution Code128 barcode PNG and check file size
// Description: Demonstrates setting barcode resolution to 250 DPI, creating a PNG image, and retrieving its file size for storage optimization.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode image parameters such as resolution, select an output format (PNG), and use the BarcodeGenerator class. Typical use cases include creating high‑quality barcodes for printing or digital storage where file size matters. Developers often need to adjust resolution and evaluate resulting image sizes to balance quality and storage constraints.
// Prompt: Set barcode resolution to 250 DPI, generate PNG, and evaluate file size for storage optimization.
// Tags: code128, resolution, png, file size, barcode generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with a custom resolution,
/// saving it as a PNG file, and reporting the resulting file size.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary directory, generates the barcode,
    /// saves it, and outputs the file path and size.
    /// </summary>
    static void Main()
    {
        // Define a unique temporary output folder
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG barcode image
        string barcodePath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator with Code128 symbology and data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Set the image resolution to 250 DPI for higher quality
            generator.Parameters.Resolution = 250f;

            // Save the barcode as a PNG file
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the file was created and report its size
        if (File.Exists(barcodePath))
        {
            long fileSize = new FileInfo(barcodePath).Length;
            Console.WriteLine($"Barcode saved to: {barcodePath}");
            Console.WriteLine($"File size: {fileSize} bytes");
        }
        else
        {
            Console.WriteLine("Failed to generate barcode image.");
        }
    }
}