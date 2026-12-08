// Title: Generate Code16K barcodes with custom X-dimension and aspect ratios
// Description: Demonstrates creating a Code16K barcode, setting the X-dimension to 2 pixels, and exporting PNG images with aspect ratios of 9 and 13.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to configure barcode parameters such as XDimension and symbology‑specific properties (e.g., Code16K.AspectRatio). Developers often need to adjust these settings to meet printing or scanning requirements, and the example illustrates using the BarcodeGenerator class with EncodeTypes.Code16K to produce PNG output.
// Prompt: Create a Code16K barcode, set XDimension.Pixels to 2, then generate two PNG files with AspectRatio 9 and 13.
// Tags: code16k, xdimension, aspectratio, png, barcode generation, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating Code16K barcodes with custom X-dimension and aspect ratios, saving them as PNG files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures barcode parameters, and saves two images.
    /// </summary>
    static void Main()
    {
        // Determine output folder path and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Text to encode in the barcode
        string codeText = "Aspose.Barcode";

        // First barcode: AspectRatio = 9
        using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, codeText))
        {
            // Set X-dimension to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            // Set Code16K specific aspect ratio
            generator.Parameters.Barcode.Code16K.AspectRatio = 9f;

            // Build file path and save as PNG
            string filePath = Path.Combine(outputDir, "Code16K_AspectRatio9.png");
            generator.Save(filePath, BarCodeImageFormat.Png);
        }

        // Second barcode: AspectRatio = 13
        using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, codeText))
        {
            // Set X-dimension to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            // Set Code16K specific aspect ratio
            generator.Parameters.Barcode.Code16K.AspectRatio = 13f;

            // Build file path and save as PNG
            string filePath = Path.Combine(outputDir, "Code16K_AspectRatio13.png");
            generator.Save(filePath, BarCodeImageFormat.Png);
        }
    }
}