// Title: Generate Auto DotCode Barcode with Custom Aspect Ratio
// Description: Creates an Auto DotCode barcode containing the text 'Aspect1', sets its aspect ratio to 1.2, and saves the image as a PNG file.
// Category-Description: This example demonstrates how to use Aspose.BarCode's generation API to produce a DotCode barcode. It showcases the BarcodeGenerator class with EncodeTypes.DotCode, configuring barcode parameters such as aspect ratio, and exporting the result to a PNG image. Developers working on product labeling, inventory tracking, or any scenario requiring high‑density 2D barcodes can refer to this pattern for quick implementation.
// Prompt: Generate an Auto DotCode barcode with text 'Aspect1', aspect ratio 1.2, and save PNG.
// Tags: dotcode, barcode, generation, png, aspectratio, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Auto DotCode barcode with a custom aspect ratio and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its aspect ratio, saves the image, and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeAspectRatio1.2.png");

        // Initialize the barcode generator for the DotCode symbology with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Aspect1"))
        {
            // Set the DotCode-specific aspect ratio to 1.2 (float).
            generator.Parameters.Barcode.DotCode.AspectRatio = 1.2f;

            // Save the generated barcode image as a PNG file to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}