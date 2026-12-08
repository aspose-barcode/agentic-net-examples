// Title: Generate PDF417 barcode with custom dimensions and save as PNG
// Description: Demonstrates configuring a PDF417 barcode's columns, rows, and aspect ratio, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Pdf417. Developers often need to customize PDF417 parameters such as column count, row count, and aspect ratio for specific data density or scanning requirements, and then export the barcode to common image formats like PNG. The snippet shows creating output directories, setting PDF417 options, and saving the result.
// Prompt: Configure PDF417 to use 7 columns, 10 rows, aspect ratio 3.5, and save generated PNG file.
// Tags: pdf417, barcode, generation, png, columns, rows, aspectratio, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a PDF417 barcode with specific layout settings and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures dimensions, and writes the image to disk.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file
        string outPath = Path.Combine(outputDir, "Pdf417_7x10_AR3_5.png");

        // Initialize the barcode generator for PDF417 with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample PDF417"))
        {
            // Set PDF417 specific parameters
            generator.Parameters.Barcode.Pdf417.Columns = 7;          // Number of columns
            generator.Parameters.Barcode.Pdf417.Rows = 10;           // Number of rows
            generator.Parameters.Barcode.Pdf417.AspectRatio = 3.5f;  // Desired aspect ratio

            // Save the generated barcode as a PNG image
            generator.Save(outPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outPath}");
    }
}