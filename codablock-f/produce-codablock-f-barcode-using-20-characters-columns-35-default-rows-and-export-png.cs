// Title: Generate Codablock‑F Barcode and Save as PNG
// Description: Creates a Codablock‑F barcode containing 20 characters, configures column count, and saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, demonstrating how to use the BarcodeGenerator class with EncodeTypes.CodablockF. It shows setting barcode parameters such as X‑dimension and column count, and exporting the result to a PNG image. Developers working with 2‑D barcodes can use similar patterns to customize size, layout, and output formats.
// Prompt: Produce a Codablock‑F barcode using 20 characters, Columns 35, default rows, and export PNG.
// Tags: codablock-f, barcode generation, png, aspose.barcode, encode types, barcode parameters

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
    /// Entry point of the example. Generates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");

        // The barcode data: exactly 20 characters as required.
        string codeText = "12345678901234567890";

        // Initialize the barcode generator with Codablock‑F symbology and the data string.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure the number of columns to 35; rows are left to auto‑determine (default).
            generator.Parameters.Barcode.Codablock.Columns = 35;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Codablock‑F barcode saved to: {outputPath}");
    }
}