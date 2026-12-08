// Title: Generate Deutsche Post Identcode barcode with custom XDimension
// Description: Demonstrates creating a Deutsche Post Identcode barcode, setting its X-dimension to 2 pixels, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DeutschePostIdentcode. Typical use cases include generating postal barcodes for mailing applications, where developers need to control barcode dimensions and export formats. The snippet shows setting barcode parameters and saving the result to a file, a common requirement for automated document processing.
// Prompt: Generate a Deutsche Post Identcode barcode with XDimension 2 pixels and save as PNG.
// Tags: barcode, deutschepostidentcode, xdimension, png, generation, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Deutsche Post Identcode barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Creates the barcode, configures XDimension, saves to PNG, and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DeutschePostIdentcode.png");

        // Initialize the barcode generator with the Deutsche Post Identcode symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.DeutschePostIdentcode, "1234567890123"))
        {
            // Set the X-dimension (module width) to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}