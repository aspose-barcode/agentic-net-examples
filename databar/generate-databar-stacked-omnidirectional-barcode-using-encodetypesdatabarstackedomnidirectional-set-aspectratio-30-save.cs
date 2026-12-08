// Title: Generate DataBar Stacked Omnidirectional barcode and save as PNG
// Description: Demonstrates creating a DataBar Stacked Omnidirectional barcode using Aspose.BarCode, configuring aspect ratio, and saving the image as PNG.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DatabarStackedOmniDirectional. Typical use cases include encoding GS1-128 data for retail, generating high‑density barcodes for small items, and customizing visual parameters such as X‑dimension and aspect ratio. Developers often need to produce PNG images for web or print workflows, and this snippet shows the essential steps.
// Prompt: Generate DataBar Stacked Omnidirectional barcode using EncodeTypes.DatabarStackedOmniDirectional, set AspectRatio 30, save PNG.
// Tags: databar, stacked omnidirectional, barcode generation, png, aspose.barcode, encode types, aspectratio

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a DataBar Stacked Omnidirectional barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a BarcodeGenerator, configures dimensions, and saves the barcode image.
    /// </summary>
    static void Main(string[] args)
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DatabarStackedOmniDirectional.png");

        // Initialize the barcode generator with the specific symbology and data
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DatabarStackedOmniDirectional, "(01)12345678901231"))
        {
            // Set the X-dimension (module width) in pixels
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Adjust the DataBar aspect ratio to 30 (highly stretched)
            gen.Parameters.Barcode.DataBar.AspectRatio = 30f;

            // Save the generated barcode as a PNG image
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}