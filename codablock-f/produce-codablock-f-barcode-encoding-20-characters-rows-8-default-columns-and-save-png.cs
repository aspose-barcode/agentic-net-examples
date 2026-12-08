// Title: Generate Codablock‑F barcode with 20 characters, 8 rows, PNG output
// Description: Demonstrates how to create a Codablock‑F barcode containing 20 characters, configure the number of rows, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.CodablockF. It shows how to set barcode parameters such as X‑dimension and row count, and how to export the barcode to common image formats. Developers working with 2‑D barcodes, especially Codablock‑F, can use this pattern to integrate barcode creation into .NET applications.
// Prompt: Produce a Codablock‑F barcode encoding 20 characters, Rows 8, default columns, and save PNG.
// Tags: codablock-f, barcode generation, png, aspose.barcode, csharp, .net

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a Codablock‑F barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a Codablock‑F barcode with specific settings and writes it to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path where the PNG image will be saved.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");

        // Initialize the barcode generator with the Codablock‑F symbology and the 20‑character data string.
        using (var generator = new BarcodeGenerator(EncodeTypes.CodablockF, "12345678901234567890"))
        {
            // Set the X‑dimension (pixel size) of the barcode modules.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Configure the barcode to use 8 rows (columns will use the default value).
            generator.Parameters.Barcode.Codablock.Rows = 8;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}