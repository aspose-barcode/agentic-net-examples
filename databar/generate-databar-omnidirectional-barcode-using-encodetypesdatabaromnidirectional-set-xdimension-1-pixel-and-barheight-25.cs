// Title: Generate DataBar Omnidirectional barcode and save as PNG
// Description: Demonstrates creating a DataBar Omnidirectional barcode using Aspose.BarCode, configuring X‑dimension and bar height, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DatabarOmniDirectional. Typical use cases include encoding GS1‑128 data for retail, setting precise barcode dimensions, and exporting to common image formats. Developers often need to customize XDimension, BarHeight, and output format when integrating barcodes into applications.
// Prompt: Generate DataBar Omnidirectional barcode using EncodeTypes.DatabarOmniDirectional, set XDimension 1 pixel and BarHeight 25 pixels, save PNG.
// Tags: databar, omnidirectional, barcode, generation, png, aspose.barcode, xdimension, barheight

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a DataBar Omnidirectional barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode with specified dimensions and writes the PNG file to disk.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarOmniDirectional.png");

        // Initialize the barcode generator with the desired symbology and data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarOmniDirectional, "(01)12345678901231"))
        {
            // Set the X dimension (module width) to 1 pixel.
            generator.Parameters.Barcode.XDimension.Pixels = 1f;

            // Set the bar height to 25 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 25f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}