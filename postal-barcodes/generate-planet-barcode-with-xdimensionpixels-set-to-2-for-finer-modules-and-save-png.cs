// Title: Generate Planet barcode with fine X-dimension and save as PNG
// Description: Demonstrates creating a Planet symbology barcode, adjusting the module size via XDimension.Pixels, and exporting the result to a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension for precise control over module size. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, common in scenarios where developers need to produce high‑resolution barcodes for printing or digital display.
// Prompt: Generate a Planet barcode with XDimension.Pixels set to 2 for finer modules and save PNG.
// Tags: planet barcode, xdimension, png, generation, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Planet barcode, sets a finer X-dimension, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define a temporary output directory and ensure it exists.
        string outputDirectory = Path.Combine(Path.GetTempPath(), "AsposeBarCodeExample");
        Directory.CreateDirectory(outputDirectory);

        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDirectory, "PlanetBarcode.png");

        // Create a barcode generator for the Planet symbology with the data "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.Planet, "123456"))
        {
            // Set the X-dimension (module width) to 2 pixels for finer barcode modules.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Planet barcode saved to: {outputPath}");
    }
}