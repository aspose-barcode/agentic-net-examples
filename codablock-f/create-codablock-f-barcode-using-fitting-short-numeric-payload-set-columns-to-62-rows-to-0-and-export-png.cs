// Title: Generate Codablock‑F Barcode and Save as PNG
// Description: Demonstrates creating a Codablock‑F barcode with a short numeric payload, configuring columns and rows, and exporting the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.CodablockF. Typical use cases include generating high‑density stacked barcodes for inventory or shipping labels, where developers need to set layout parameters such as columns and rows before saving the result in common image formats like PNG.
// Prompt: Create a Codablock‑F barcode using a fitting short numeric payload, set Columns to 62, Rows to 0, and export PNG.
// Tags: codablockf, barcode, generation, png, aspose.barcode, encode types, columns, rows

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Codablock‑F barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures dimensions, and writes the file.
    /// </summary>
    static void Main()
    {
        // Determine the output directory path relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists; create it if it does not.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "CodablockF.png");

        // Initialize the barcode generator with Codablock‑F type and a short numeric payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.CodablockF, "1234567890"))
        {
            // Set the X-dimension (module width) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Configure Codablock‑F specific layout: 62 columns and automatic row calculation (0).
            generator.Parameters.Barcode.Codablock.Columns = 62;
            generator.Parameters.Barcode.Codablock.Rows = 0;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}