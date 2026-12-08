// Title: Generate High‑Resolution PNG DataMatrix Barcode with Fixed Dimensions
// Description: Demonstrates how to configure Aspose.BarCode to produce a high‑resolution PNG barcode using AutoSizeMode.Interpolation and explicit image width/height.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to create raster images. Typical scenarios include printing, labeling, and embedding barcodes in documents where precise size and resolution are required. Developers often need to control image dimensions, DPI, and scaling behavior for high‑quality output.
// Prompt: Configure AutoSizeMode to Interpolation, set ImageWidth and ImageHeight, and generate a high‑resolution PNG barcode.
// Tags: datamatrix, barcode generation, high resolution, png, autosizemode, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a high‑resolution PNG DataMatrix barcode
/// with fixed pixel dimensions using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and saves it to a temporary folder.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare output directory
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "HighResBarcode.png");

        // --------------------------------------------------------------------
        // Create and configure the barcode generator
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ASPOSE"))
        {
            // Set the rendering resolution to 300 DPI for high quality
            generator.Parameters.Resolution = 300f;

            // Use interpolation when automatically sizing the barcode image
            generator.Parameters.AutoSizeMode = AutoSizeMode.Interpolation;

            // Specify exact image dimensions in pixels
            generator.Parameters.ImageWidth.Pixels = 1200f;
            generator.Parameters.ImageHeight.Pixels = 600f;

            // Optional: adjust the module (dot) size of the DataMatrix
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }
}