// Title: Generate Auto DotCode Barcode and Save as PNG
// Description: Demonstrates creating an Auto DotCode barcode with the text 'Beta', configuring columns and aspect ratio, and saving the image as a PNG file.
// Category-Description: Shows how to use Aspose.BarCode's BarcodeGenerator to produce DotCode symbology. This example belongs to the barcode generation category, covering setting barcode parameters such as XDimension, DotCode columns, and aspect ratio, then exporting to common image formats. Developers working with barcode creation, especially DotCode, can reference this pattern for quick integration.
// Prompt: Generate an Auto DotCode barcode with text 'Beta', columns 9, aspect ratio 2.0, and save PNG.
// Tags: dotcode, barcode, generation, png, aspose.barcode, image, csharp

using System;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point that generates a DotCode barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Creates a BarcodeGenerator for DotCode, configures parameters, and writes the barcode image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file name
        string outputPath = "DotCodeBeta.png";

        // Initialize the generator with DotCode symbology and the desired text
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DotCode, "Beta"))
        {
            // Optional: set the module (dot) size in pixels
            gen.Parameters.Barcode.XDimension.Pixels = 5;

            // Configure DotCode-specific layout: number of columns and aspect ratio
            gen.Parameters.Barcode.DotCode.Columns = 9;
            gen.Parameters.Barcode.DotCode.AspectRatio = 2.0f;

            // Save the generated barcode as a PNG image
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode has been saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}