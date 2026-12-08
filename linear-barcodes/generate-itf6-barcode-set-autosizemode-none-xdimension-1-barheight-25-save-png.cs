// Title: Generate ITF6 Barcode and Save as PNG
// Description: Creates an ITF6 barcode with specific dimensions and saves it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes to produce barcodes. It covers configuring barcode parameters such as AutoSizeMode, XDimension, and BarHeight, which are common tasks when developers need precise control over barcode appearance for packaging, labeling, or inventory systems.
// Prompt: Generate an ITF6 barcode, set AutoSizeMode None, XDimension 1, BarHeight 25, save PNG.
// Tags: itf6, barcode, generation, autosizemode, xdimension, barheight, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an ITF6 barcode using Aspose.BarCode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures its size, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF6Barcode.png");

        // Initialize the barcode generator with ITF6 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Disable automatic sizing to allow manual dimension control.
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Set the X-dimension (module width) to 1 pixel.
            generator.Parameters.Barcode.XDimension.Pixels = 1f;

            // Set the bar height to 25 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 25f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}