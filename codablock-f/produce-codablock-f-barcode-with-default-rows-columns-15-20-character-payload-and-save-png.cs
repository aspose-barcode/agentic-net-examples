// Title: Generate Codablock‑F Barcode and Save as PNG
// Description: Creates a Codablock‑F barcode with a 20‑character numeric payload, sets the column count to 15 while using default rows, and saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to configure Codablock‑F parameters such as columns and rows using the BarcodeGenerator class. Typical use cases include creating high‑density stacked barcodes for inventory, shipping, or document tracking. Developers often need to adjust layout settings and export the barcode to common image formats like PNG.
// Prompt: Produce a Codablock‑F barcode with default rows, Columns 15, 20‑character payload, and save PNG.
// Tags: codablock-f, barcode generation, png output, aspose.barcode, encode types, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codablock‑F barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Define the full path for the PNG file
        string outputPath = Path.Combine(outputDir, "CodablockF.png");

        // Define the 20‑character numeric payload for the barcode
        string codeText = "12345678901234567890";

        // Initialize the generator with Codablock‑F symbology and the payload
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Set the number of columns to 15; rows = 0 uses the default row count
            generator.Parameters.Barcode.Codablock.Columns = 15;
            generator.Parameters.Barcode.Codablock.Rows = 0;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}