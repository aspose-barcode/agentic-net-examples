// Title: Generate Codablock‑F barcode and save as PNG
// Description: Demonstrates creating a Codablock‑F barcode with a 20‑character payload, configuring its matrix size, and exporting it to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.CodablockF. It shows setting specific Codablock‑F parameters such as columns and rows, adjusting module size, and saving the result in a common image format. Developers working with 2‑D barcode symbologies can reference this pattern for custom layout and image output needs.
// Prompt: Produce a Codablock‑F barcode using 20 characters, Columns 60, Rows 40, and save PNG.
// Tags: codablock-f, barcode generation, png output, aspose.barcode, encode types, 2d barcode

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
    /// Generates a Codablock‑F barcode with specified dimensions and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "CodablockF.png");

        // 20‑character data to encode.
        string codeText = "12345678901234567890";

        // Initialize the barcode generator with Codablock‑F symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Configure the matrix layout: 60 columns and 40 rows.
            generator.Parameters.Barcode.Codablock.Columns = 60;
            generator.Parameters.Barcode.Codablock.Rows = 40;

            // Optional: set the module (pixel) size for finer control over image resolution.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}