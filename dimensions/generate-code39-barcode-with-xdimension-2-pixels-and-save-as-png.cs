// Title: Generate Code39 barcode with custom XDimension
// Description: Demonstrates creating a Code39 barcode, setting the X-dimension to 2 pixels, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension using the BarcodeGenerator class. Typical use cases include generating machine-readable labels for inventory, shipping, or product identification. Developers often need to customize size, symbology, and output format when integrating barcode creation into .NET applications.
// Prompt: Generate a Code39 barcode with XDimension 2 pixels and save as PNG.
// Tags: code39, barcode, generation, xdimension, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code39 barcode with a specific X-dimension and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its X-dimension, saves the image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code39.png");

        // Initialize the barcode generator with Code39 symbology and the desired data string
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "HELLO123"))
        {
            // Set the X-dimension (module width) to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}