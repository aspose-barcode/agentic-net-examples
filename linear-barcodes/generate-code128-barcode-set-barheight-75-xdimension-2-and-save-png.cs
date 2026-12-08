// Title: Generate Code128 Barcode and Save as PNG
// Description: Creates a Code128 barcode with specific dimensions and saves it as a PNG file.
// Category-Description: This example demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. It covers setting barcode symbology (EncodeTypes), adjusting visual parameters such as XDimension and BarHeight, and exporting the result with BarCodeImageFormat. Typical use cases include creating labels, inventory tags, and shipping marks where Code128 is required. Developers often need to customize size and format before saving the image.
// Prompt: Generate a Code128 barcode, set BarHeight 75, XDimension 2, and save PNG.
// Tags: code128, barcode, generation, png, aspose.barcode, xdimension, barheight

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Code128 barcode with custom dimensions and save it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures its size, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "code128.png");

        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set the X dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Set the barcode bar height to 75 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 75;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}