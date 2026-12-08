// Title: Generate high‑resolution Code128 barcode and save as JPEG
// Description: This example creates a Code128 barcode, sets the image resolution to 300 DPI, and saves it as a high‑resolution JPEG file.
// Category-Description: Demonstrates Aspose.BarCode image generation with resolution control. Uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce raster images. Common for applications needing printable barcodes at specific DPI, such as packaging, shipping labels, or inventory systems.
// Prompt: Configure barcode resolution to 300 DPI and save the generated image as a high‑resolution JPEG.
// Tags: code128, resolution, jpeg, image generation, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode image with a specified resolution
/// and saves it as a JPEG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Creates the output directory, generates the barcode, sets resolution to 300 DPI,
    /// saves the image as JPEG, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the output folder relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists; create it if it does not.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the resulting JPEG image.
        string outputPath = Path.Combine(outputDir, "barcode_300dpi.jpg");

        // Initialize the barcode generator with Code128 symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the image resolution to 300 dots per inch.
            generator.Parameters.Resolution = 300f;

            // Save the generated barcode as a JPEG file at the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}