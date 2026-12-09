// Title: Generate Code128 barcode PNG with custom dimensions
// Description: Demonstrates creating a Code128 barcode image with a 2‑pixel X‑dimension and 50‑pixel bar height, saved as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode visual parameters such as XDimension and BarHeight using the BarcodeGenerator class. Typical use cases include producing high‑resolution barcodes for packaging, labeling, or inventory systems where precise sizing is required. Developers often need to set pixel‑based dimensions and export the result to common image formats like PNG.
// Prompt: Generate a Code128 PNG with XDimension two pixels and BarHeight fifty pixels.
// Tags: code128, barcode, generation, png, xdimension, barheight, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode PNG with specific dimensions using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a temporary output folder, configures the barcode generator,
    /// saves the barcode as a PNG file, and writes the file path to the console.
    /// </summary>
    static void Main()
    {
        // Determine a unique temporary directory for the output file.
        string outputDir = Path.Combine(Path.GetTempPath(), "Code128Example_" + Guid.NewGuid().ToString("N"));
        // Ensure the directory exists.
        Directory.CreateDirectory(outputDir);
        // Build the full path for the PNG file.
        string outputPath = Path.Combine(outputDir, "code128.png");

        // Initialize the barcode generator for Code128 with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            // Set the bar height to 50 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 50f;
            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}