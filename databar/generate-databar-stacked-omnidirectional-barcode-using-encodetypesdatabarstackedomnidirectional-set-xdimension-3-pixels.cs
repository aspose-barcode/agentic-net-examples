// Title: Generate DataBar Stacked Omnidirectional barcode and save as PNG
// Description: Demonstrates creating a DataBar Stacked Omnidirectional barcode using Aspose.BarCode, configuring XDimension and AspectRatio, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes to produce high‑density DataBar symbols. Typical use cases include retail product labeling, inventory tracking, and point‑of‑sale applications where compact, machine‑readable barcodes are required. Developers often need to adjust visual parameters such as XDimension and AspectRatio to meet scanner specifications and branding guidelines.
// Prompt: Generate DataBar Stacked Omnidirectional barcode using EncodeTypes.DatabarStackedOmniDirectional, set XDimension 3 pixels and AspectRatio 25, save PNG.
// Tags: databar, stacked omnidirectional, barcode generation, png, aspose.barcode, xdimension, aspectratio

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DataBar Stacked Omnidirectional barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode, configures its dimensions, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarStackedOmniDirectional.png");

        // Initialize the barcode generator with the desired symbology and data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarStackedOmniDirectional, "(01)12345678901231"))
        {
            // Set the X-dimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Adjust the DataBar aspect ratio to 25 to control the symbol's height.
            generator.Parameters.Barcode.DataBar.AspectRatio = 25f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}