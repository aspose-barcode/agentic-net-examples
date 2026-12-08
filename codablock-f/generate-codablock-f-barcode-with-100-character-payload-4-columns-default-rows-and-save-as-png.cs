// Title: Generate Codablock‑F barcode with custom columns and save as PNG
// Description: Creates a Codablock‑F barcode containing a 100‑character payload, configures it to use four columns, and saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, demonstrating how to use the BarcodeGenerator class with EncodeTypes.CodablockF. It shows setting Codablock‑F specific parameters such as columns and rows, adjusting module size, and exporting the result to common image formats. Developers working with 2‑D barcodes can refer to this pattern for creating custom‑sized Codablock‑F symbols for inventory, tracking, or data‑matrix‑like applications.
// Prompt: Generate a Codablock‑F barcode with a 100‑character payload, 4 columns, default rows, and save as PNG.
// Tags: codablock-f, barcode generation, png, aspose.barcode, encode types, 2d barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a Codablock‑F barcode with a specific payload,
/// column configuration, and saving the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "CodablockF.png");

        // Create a 100‑character payload consisting of repeated 'A' characters.
        string payload = new string('A', 100);

        // Initialize the barcode generator with Codablock‑F symbology and the payload.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.CodablockF, payload))
        {
            // Set the number of columns to 4; rows are left at default (0) to let the library calculate.
            gen.Parameters.Barcode.Codablock.Columns = 4;
            gen.Parameters.Barcode.Codablock.Rows = 0;

            // Optionally adjust the module (X) dimension to 2 pixels for better visibility.
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a PNG image to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}