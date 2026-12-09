// Title: Generate Auto DotCode barcode and save as PNG
// Description: Creates an Auto DotCode barcode with the text 'Alpha', configures rows and aspect ratio, and saves it as a PNG image.
// Category-Description: This example demonstrates how to use Aspose.BarCode's generation API to produce a DotCode (Auto) barcode. It showcases the BarcodeGenerator class with EncodeTypes.DotCode, configuring barcode-specific parameters such as rows and aspect ratio, and saving the result in PNG format. Developers working with barcode creation for labeling, inventory, or tracking often need to customize symbology settings and export images for downstream systems.
// Prompt: Generate an Auto DotCode barcode with text 'Alpha', rows 7, aspect ratio 1.5, and save PNG.
// Tags: dotcode, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Auto DotCode barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its properties, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeAlpha.png");

        // Initialize the barcode generator with DotCode symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Alpha"))
        {
            // Set DotCode-specific parameters: number of rows and the aspect ratio.
            generator.Parameters.Barcode.DotCode.Rows = 7;
            generator.Parameters.Barcode.DotCode.AspectRatio = 1.5f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}