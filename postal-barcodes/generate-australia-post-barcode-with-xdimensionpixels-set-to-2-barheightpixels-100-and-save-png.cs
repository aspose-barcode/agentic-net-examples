// Title: Generate Australia Post barcode with custom dimensions
// Description: Demonstrates creating an Australia Post barcode, setting XDimension to 2 pixels and BarHeight to 100 pixels, then saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode appearance using the BarcodeGenerator class and its Parameters property. Typical use cases include generating shipping labels or postal barcodes with specific size requirements. Developers often need to adjust dimensions, format, and output type when integrating barcode creation into automated workflows.
// Prompt: Generate an Australia Post barcode with XDimension.Pixels set to 2, BarHeight.Pixels 100, and save PNG.
// Tags: australia post, barcode generation, xdimension, barheight, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Australia Post barcode with specific dimensions
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Creates the output directory, configures the barcode generator,
    /// sets XDimension and BarHeight, saves the image, and writes the result path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output folder relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir); // Ensure the folder exists

        // Full path for the generated PNG file
        string filePath = Path.Combine(outputDir, "AustraliaPost.png");

        // The data to encode in the barcode (Australia Post format)
        string codeText = "1101234567";

        // Initialize the generator with the Australia Post symbology and the code text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, codeText))
        {
            // Set the width of the smallest bar element to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Set the height of the barcode bars to 100 pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 100;

            // Save the generated barcode as a PNG image
            generator.Save(filePath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Australia Post barcode saved to: {filePath}");
    }
}