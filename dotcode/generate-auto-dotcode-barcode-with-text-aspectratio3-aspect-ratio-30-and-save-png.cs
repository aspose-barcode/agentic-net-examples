// Title: Generate Auto DotCode barcode with aspect ratio 3 and save as PNG
// Description: This example creates an Auto DotCode barcode containing the text "AspectRatio3", sets its aspect ratio to 3.0, and saves the result as a PNG image.
// Category-Description: Demonstrates how to generate barcodes using Aspose.BarCode's BarcodeGenerator class. The example shows configuring DotCode‑specific parameters, such as aspect ratio, and exporting the barcode to a common image format. Ideal for developers needing to produce high‑density DotCode symbols for inventory, tracking, or packaging applications.
// Prompt: Generate an Auto DotCode barcode with text 'AspectRatio3', aspect ratio 3.0, and save PNG.
// Tags: dotcode, barcode-generation, png, aspose.barcode, aspose.barcode.generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point that generates a DotCode barcode with a custom aspect ratio and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Creates a DotCode barcode containing the text "AspectRatio3", sets its aspect ratio to 3.0, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "dotcode_aspectratio3.png");

        // Initialize the barcode generator for the DotCode symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "AspectRatio3"))
        {
            // Set the DotCode-specific aspect ratio to 3.0 (float).
            generator.Parameters.Barcode.DotCode.AspectRatio = 3.0f;

            // Save the generated barcode image as a PNG file to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}