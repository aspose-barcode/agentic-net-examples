// Title: Generate non-square barcode using interpolation mode
// Description: Demonstrates creating a DataMatrix barcode with a rectangular aspect ratio by setting ImageHeight lower than ImageWidth in interpolation mode.
// Category-Description: This example belongs to the Aspose.BarCode image customization category, showing how to control barcode image size and aspect ratio. It uses the BarcodeGenerator class with AutoSizeMode.Interpolation, EncodeTypes, and BarCodeImageFormat to produce custom‑sized images. Developers often need to generate non‑square barcodes for UI layouts, printed labels, or when fitting barcodes into constrained spaces.
// Prompt: Generate a barcode with a non‑square aspect ratio by setting ImageHeight lower than ImageWidth in Interpolation mode.
// Tags: datamatrix, barcode generation, non-square, interpolation, image dimensions, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataMatrix barcode with a non‑square aspect ratio using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, sets custom dimensions, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "NonSquareBarcode.png");

        // Initialize the barcode generator with DataMatrix symbology and sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ASPOSE"))
        {
            // Enable interpolation mode to allow explicit image size settings
            generator.Parameters.AutoSizeMode = AutoSizeMode.Interpolation;

            // Set a rectangular size: width larger than height
            generator.Parameters.ImageWidth.Pixels = 300f;
            generator.Parameters.ImageHeight.Pixels = 150f;

            // Optional: adjust XDimension to control barcode density
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}