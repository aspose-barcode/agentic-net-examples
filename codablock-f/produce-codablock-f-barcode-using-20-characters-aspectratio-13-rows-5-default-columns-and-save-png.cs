// Title: Generate a Codablock‑F barcode and save as PNG
// Description: Demonstrates creating a Codablock‑F barcode with 20 characters, custom aspect ratio and rows, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and Codablock parameters. Typical use cases include generating high‑density 2‑D barcodes for packaging, inventory, or document tracking. Developers often need to adjust dimensions, aspect ratio, and layout before exporting to common image formats.
// Prompt: Produce a Codablock‑F barcode using 20 characters, AspectRatio 13, Rows 5, default columns, and save PNG.
// Tags: codablock-f, barcode generation, png, aspose.barcode, aspose.barcode.generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Entry point for the Codablock‑F barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Codablock‑F barcode with specified parameters and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the data to encode (20 characters)
        string codeText = "12345678901234567890";

        // Determine the output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");

        // Initialize the barcode generator with Codablock‑F symbology and the data
        using (var generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Optional: set module (pixel) size for better image resolution
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Set the aspect ratio to 13 (width/height)
            generator.Parameters.Barcode.Codablock.AspectRatio = 13;

            // Set the number of rows; columns remain at default values
            generator.Parameters.Barcode.Codablock.Rows = 5;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}