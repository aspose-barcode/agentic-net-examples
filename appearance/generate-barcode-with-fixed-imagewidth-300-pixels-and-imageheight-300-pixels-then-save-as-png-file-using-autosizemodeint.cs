// Title: Generate a fixed-size DataMatrix barcode and save as PNG using AutoSizeMode.Interpolation
// Description: This example creates a DataMatrix barcode with a fixed image size of 300 × 300 pixels and saves it as a PNG file. It demonstrates how to control image dimensions and scaling mode with Aspose.BarCode.
// Category-Description: Aspose.BarCode – Barcode Generation – Image sizing and scaling. Shows how to use BarcodeGenerator, set AutoSizeMode, and specify ImageWidth/ImageHeight for common scenarios such as creating QR or DataMatrix codes with exact pixel dimensions. Developers often need to produce barcodes that fit predefined UI layouts or print templates, and this pattern illustrates the typical API usage.
// Prompt: Generate a barcode with fixed ImageWidth 300 pixels and ImageHeight 300 pixels, then save as PNG file using AutoSizeMode.Interpolation.
// Tags: datamatrix, barcode generation, image sizing, png, autosizemode, interpolation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataMatrix barcode with fixed dimensions and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Creates the barcode and writes it to disk.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator for DataMatrix symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ASPOSE"))
        {
            // Use interpolation to scale the barcode image while preserving quality.
            generator.Parameters.AutoSizeMode = AutoSizeMode.Interpolation;

            // Set the exact image width and height to 300 pixels each.
            generator.Parameters.ImageWidth.Pixels = 300f;
            generator.Parameters.ImageHeight.Pixels = 300f;

            // Optionally adjust the X dimension (module size) of the barcode.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}