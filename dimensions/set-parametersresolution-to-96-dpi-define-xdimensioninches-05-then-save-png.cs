// Title: Generate Code128 Barcode with Custom Resolution and X-Dimension and Save as PNG
// Description: This example creates a Code128 barcode, sets the image resolution to 96 dpi and the X‑dimension to 0.5 inches, then saves the result as a PNG file.
// Category-Description: Demonstrates basic Aspose.BarCode generation operations, covering the BarcodeGenerator class, setting Parameters such as Resolution and XDimension, and exporting to common image formats. Useful for developers needing to customize barcode size and quality for printing or web display. Part of a collection of examples on barcode creation, formatting, and image output.
// Prompt: Set Parameters.Resolution to 96 dpi, define XDimension.Inches 0.5, then save PNG.
// Tags: code128, barcode, resolution, x-dimension, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with custom resolution and X‑dimension, then saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output folder, configures barcode parameters, saves the image, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // Define and ensure the output directory exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator with Code128 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set image resolution to 96 DPI
            generator.Parameters.Resolution = 96f;

            // Define the X-dimension (module width) as 0.5 inches
            generator.Parameters.Barcode.XDimension.Inches = 0.5f;

            // Save the barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}