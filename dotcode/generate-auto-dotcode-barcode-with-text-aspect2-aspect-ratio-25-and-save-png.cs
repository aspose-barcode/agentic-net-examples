// Title: Generate Auto DotCode barcode with custom aspect ratio and save as PNG
// Description: Demonstrates creating an Auto DotCode barcode with the text 'Aspect2', setting its aspect ratio to 2.5, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DotCode to produce barcodes. Typical use cases include creating machine-readable codes for product labeling, inventory tracking, and document automation. Developers often need to customize barcode parameters such as aspect ratio, size, and output format, then save the image for downstream processing.
// Prompt: Generate an Auto DotCode barcode with text 'Aspect2', aspect ratio 2.5, and save PNG.
// Tags: dotcode, barcode, generation, png, aspose.barcode, aspectratio

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Auto DotCode barcode, configures its aspect ratio,
/// and saves the barcode image as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command-line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeAspect2.png");

        // Initialize the barcode generator with DotCode symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Aspect2"))
        {
            // Set the aspect ratio of the DotCode barcode to 2.5 (width to height).
            generator.Parameters.Barcode.DotCode.AspectRatio = 2.5f;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image to the console.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}