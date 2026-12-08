// Title: Uniform Padding for Barcode Image and Save as PNG
// Description: Demonstrates how to apply a 10‑pixel padding on all sides of a barcode using Aspose.BarCode and save the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of the BarcodeGenerator class and its Parameters.Barcode.Padding properties to control whitespace around the barcode. Typical scenarios include preparing barcodes for printing or embedding in documents where consistent margins are required. Developers often need to adjust padding to meet layout specifications or scanner requirements.
// Prompt: Apply uniform padding of 10 pixels on all sides using Padding.Left, Right, Top, Bottom, then save PNG image.
// Tags: barcode, padding, code128, png, aspose.barcode, image generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with uniform 10‑pixel padding
/// on all sides and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the output directory, configures the barcode,
    /// applies padding, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");

        // Ensure the output directory exists; create it if it does not.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full path for the resulting PNG file.
        string outputFile = Path.Combine(outputDir, "BarcodePadding10Pixels.png");

        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Apply uniform padding of 10 pixels on each side.
            generator.Parameters.Barcode.Padding.Left.Pixels = 10f;
            generator.Parameters.Barcode.Padding.Top.Pixels = 10f;
            generator.Parameters.Barcode.Padding.Right.Pixels = 10f;
            generator.Parameters.Barcode.Padding.Bottom.Pixels = 10f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode image saved to: {outputFile}");
    }
}