// Title: Generate Code128 barcode with custom XDimension and save as PNG
// Description: Demonstrates setting the XDimension (module width) to 8 pixels for a Code128 barcode and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode parameters such as XDimension using the BarcodeGenerator class. Typical use cases include adjusting module size for printing clarity or meeting specific scanner requirements. Developers often need to modify barcode dimensions and export images in various formats using EncodeTypes, BarCodeImageFormat, and related API classes.
// Prompt: Adjust XDimension to 8 pixels for primary barcode generation and save PNG image reflecting new module size.
// Tags: barcode, code128, generation, xdimension, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with a custom XDimension
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Creates a temporary directory, configures the barcode generator,
    /// sets the XDimension to 8 pixels, and saves the result as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define and create a temporary output directory
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeExample");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the output PNG file
        string outputPath = Path.Combine(outputDir, "Barcode_XDimension8.png");

        // Initialize the barcode generator with Code128 symbology and sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Adjust the XDimension (module width) to 8 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 8f;

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}