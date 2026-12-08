// Title: Generate Codablock‑F barcode with 1000 characters
// Description: Demonstrates creating a Codablock‑F barcode containing 1000 characters, setting the X‑dimension to 5 pixels, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.CodablockF. It shows typical steps such as configuring barcode parameters (e.g., XDimension), providing a long data string, and exporting the result to a PNG file. Developers working on high‑capacity 2‑D barcodes can refer to this pattern for similar use cases.
// Prompt: Produce a Codablock‑F barcode using 1000 characters, XDimension 5 pixels, and output PNG image.
// Tags: codablockf, barcode generation, xdimension, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a Codablock‑F barcode with a large data payload.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode, saves it as PNG, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF_1000.png");

        // Create a string consisting of 1000 'A' characters to encode
        string codeText = new string('A', 1000);

        // Initialize the barcode generator with CodablockF symbology and the data string
        using (var generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Set the X dimension (module width) to 5 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}