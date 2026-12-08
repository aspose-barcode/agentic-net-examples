// Title: Generate Codablock‑F Barcode and Save as PNG
// Description: Creates a Codablock‑F barcode with a short numeric payload, configures 0 columns and 44 rows, and saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, demonstrating how to use the BarcodeGenerator class with EncodeTypes.CodablockF. It shows setting barcode dimensions, configuring Codablock‑F specific parameters such as columns and rows, and exporting the result to common image formats. Developers working with 2‑D barcodes can use this pattern to customize layout and output for inventory, tracking, or data‑matrix style applications.
// Prompt: Generate a Codablock‑F barcode with a fitting short numeric payload, 0 columns, 44 rows, and save the PNG image.
// Tags: codablock-f, barcode generation, png output, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a Codablock‑F barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output folder, configures the barcode, and writes the image file.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "CodablockF.png");

        // Initialize the barcode generator with Codablock‑F symbology and a short numeric payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.CodablockF, "1234567890"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Configure Codablock‑F specific layout: 0 columns (auto) and 44 rows.
            generator.Parameters.Barcode.Codablock.Columns = 0;
            generator.Parameters.Barcode.Codablock.Rows = 44;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}