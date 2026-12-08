// Title: Generate Code39Extended Barcode and Export as PNG
// Description: Creates a Code39FullASCII (Code 39 Extended) barcode, disables auto‑sizing, sets a fixed bar height of 30 px, and saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, demonstrating how to configure barcode parameters such as AutoSizeMode and BarHeight for Code 39 Extended symbology. It uses the BarcodeGenerator class together with EncodeTypes, AutoSizeMode, and BarCodeImageFormat to produce raster images. Developers often need to generate barcodes with precise dimensions for printing or embedding in documents, and this snippet shows the typical steps for creating and exporting a barcode image.
// Prompt: Generate a Code39Extended barcode, apply AutoSizeMode None, set BarHeight to 30, export PNG.
// Tags: code39, barcode, generation, autosizemode, barheight, png, aspose.barcode, raster image

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code 39 Extended barcode, configuring size parameters,
/// and saving it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code39FullASCII.png");

        // Create a BarcodeGenerator for Code39FullASCII (Code 39 Extended) with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "CODE39EXT"))
        {
            // Disable automatic sizing to allow manual dimension control.
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Set a fixed bar height of 30 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 30f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}