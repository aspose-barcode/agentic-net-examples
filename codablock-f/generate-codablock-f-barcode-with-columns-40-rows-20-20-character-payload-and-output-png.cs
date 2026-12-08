// Title: Generate Codablock‑F barcode with custom dimensions and save as PNG
// Description: Demonstrates creating a Codablock‑F barcode with a 20‑character payload, configuring columns and rows, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.CodablockF. It shows setting barcode parameters such as X‑dimension, column and row counts, and exporting to common image formats. Developers working with 2‑D barcodes can reference this pattern for customizing layout and output in .NET applications.
// Prompt: Generate a Codablock‑F barcode with Columns 40, Rows 20, 20‑character payload, and output PNG.
// Tags: codablockf, barcode generation, png output, aspose.barcode, csharp, .net

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codablock‑F barcode with specific dimensions and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the barcode content (20 characters)
        string codeText = "12345678901234567890";

        // Determine the output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "CodablockF.png");

        // Initialize the generator with CodablockF symbology and the payload
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Set the X-dimension (pixel size) of the barcode modules
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure the matrix size: 40 columns and 20 rows
            generator.Parameters.Barcode.Codablock.Columns = 40;
            generator.Parameters.Barcode.Codablock.Rows = 20;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the PNG file was saved
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}