// Title: Generate Dutch KIX barcode and save as PNG
// Description: Demonstrates creating a Dutch KIX barcode with a custom bar height and exporting it to a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DutchKIX. Typical use cases include creating product identifiers, shipping labels, or inventory tags where Dutch KIX symbology is required. Developers often need to adjust visual parameters such as bar height and output format, then save the result to a file.
// Prompt: Generate a Dutch KIX barcode, set BarHeight.Pixels 85, and save as PNG image.
// Tags: barcode, kix, generation, png, aspose.barcode, barheight

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Dutch KIX barcode, sets a custom bar height,
/// and saves the result as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDir);
        // Build the full file path for the resulting PNG image.
        string outPath = Path.Combine(outputDir, "DutchKIX.png");

        // Create a barcode generator for the Dutch KIX symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DutchKIX, "123456ASPOSE"))
        {
            // Set the bar height to 85 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 85;
            // Save the generated barcode as a PNG file.
            generator.Save(outPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outPath}");
    }
}