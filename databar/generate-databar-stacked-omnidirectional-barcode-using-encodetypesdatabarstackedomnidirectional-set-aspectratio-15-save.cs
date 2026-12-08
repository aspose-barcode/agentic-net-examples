// Title: Generate DataBar Stacked Omnidirectional barcode and save as PNG
// Description: Demonstrates creating a DataBar Stacked Omnidirectional barcode using Aspose.BarCode, setting its aspect ratio, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DatabarStackedOmniDirectional. Typical use cases include retail product encoding, inventory tracking, and any scenario requiring high‑density linear barcodes. Developers often need to adjust visual parameters such as X‑dimension and aspect ratio to meet scanner specifications, then export the barcode to common image formats.
// Prompt: Generate DataBar Stacked Omnidirectional barcode using EncodeTypes.DatabarStackedOmniDirectional, set AspectRatio 15, save PNG.
// Tags: databar, stacked omnidirectional, barcode generation, png, aspose.barcode, encode types, aspect ratio

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DataBar Stacked Omnidirectional barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarStackedOmniDirectional.png");

        // Initialize the barcode generator with the desired symbology and data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarStackedOmniDirectional, "(01)12345678901231"))
        {
            // Set the X-dimension (module width) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Adjust the DataBar aspect ratio to 15 for the required visual density.
            generator.Parameters.Barcode.DataBar.AspectRatio = 15;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}