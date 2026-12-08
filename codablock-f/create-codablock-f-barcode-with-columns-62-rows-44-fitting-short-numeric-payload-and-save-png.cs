// Title: Create Codablock‑F barcode with custom columns, rows and save as PNG
// Description: This example generates a Codablock‑F 2‑D barcode using a short numeric payload, configures the barcode layout to 62 columns and 44 rows, and writes the result to a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for 2‑D symbologies. It uses the BarcodeGenerator class with EncodeTypes.CodablockF, showing how to adjust layout parameters (columns, rows, X‑dimension) and export the image. Typical scenarios include creating high‑density data matrix codes for packaging, inventory, or document tracking where developers need precise control over barcode size and format.
// Prompt: Create a Codablock‑F barcode with Columns 62, Rows 44, a fitting short numeric payload, and save PNG.
// Tags: codablock-f, barcode, generation, png, aspose.barcode, encode-types, dimensions

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Program entry point demonstrating Codablock‑F barcode generation.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Codablock‑F barcode with specified columns and rows, then saves it as a PNG image.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");
        // Short numeric payload to encode
        string codeText = "1234567890";

        // Initialize the barcode generator with Codablock‑F symbology and payload
        using (var generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Configure the barcode layout: set maximum columns and rows
            generator.Parameters.Barcode.Codablock.Columns = 62;
            generator.Parameters.Barcode.Codablock.Rows = 44;

            // Optional: define the module (pixel) size for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}