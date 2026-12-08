// Title: Generate a Codablock‑F barcode with custom aspect ratio and X‑dimension
// Description: Demonstrates creating a Codablock‑F barcode containing 400 characters, setting an aspect ratio of 25 and a 1‑pixel X‑dimension, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension and Codablock aspect ratio using the BarcodeGenerator class. Typical use cases include producing high‑density 2‑D barcodes for packaging, inventory, or document tracking where precise size control is required. Developers often need to adjust these settings to meet printer or scanner specifications.
// Prompt: Create a Codablock‑F barcode with AspectRatio 25, XDimension 1 pixel, 400 characters, and output PNG.
// Tags: codablock-f, barcode generation, aspect ratio, xdimension, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a Codablock‑F barcode with custom settings and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures dimensions, and writes the image file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "CodablockF.png");

        // Create a 400‑character string consisting of repeated 'A' characters.
        string codeText = new string('A', 400); // 400 characters

        // Initialize the barcode generator with Codablock‑F symbology and the data string.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Set the X‑dimension (module width) to 1 pixel.
            generator.Parameters.Barcode.XDimension.Pixels = 1;

            // Configure the Codablock‑F specific aspect ratio to 25.
            generator.Parameters.Barcode.Codablock.AspectRatio = 25;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}