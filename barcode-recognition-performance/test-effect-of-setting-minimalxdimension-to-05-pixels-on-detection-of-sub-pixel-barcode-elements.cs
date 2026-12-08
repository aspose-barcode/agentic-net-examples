// Title: Effect of MinimalXDimension on Sub‑Pixel Barcode Detection
// Description: Demonstrates how setting MinimalXDimension to 0.5 pixels influences the recognition of a barcode whose X‑dimension is smaller than a single pixel.
// Category-Description: Shows Aspose.BarCode barcode generation and recognition workflow, focusing on the QualitySettings.XDimension options. Typical use cases include fine‑tuning detection of low‑resolution or sub‑pixel barcodes using classes BarcodeGenerator, BarCodeReader, and related settings. Developers often adjust MinimalXDimension to improve read rates for small‑module barcodes.
// Prompt: Test the effect of setting MinimalXDimension to 0.5 pixels on detection of sub‑pixel barcode elements.
// Tags: code128, minimalxdimension, subpixel, barcode generation, barcode recognition, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with a sub‑pixel XDimension,
/// then reads it using default settings and with MinimalXDimension set to 0.5 pixels.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, performs two recognition passes,
    /// and outputs the detection results.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder to store the generated barcode image
        string folder = Path.Combine(Path.GetTempPath(), "MinimalXDimTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        string imagePath = Path.Combine(folder, "barcode.png");

        // Generate a Code128 barcode with a sub‑pixel XDimension (0.5 point ≈ 0.66 pixel at 96 dpi)
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Test123"))
        {
            generator.Parameters.Barcode.XDimension.Point = 0.5f;
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to generate barcode image.");
            return;
        }

        // -----------------------------------------------------------------
        // Read the barcode using default recognition settings
        // -----------------------------------------------------------------
        int defaultCount = 0;
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            var results = reader.ReadBarCodes();
            defaultCount = results.Length;
            foreach (var result in results)
            {
                Console.WriteLine($"Default detection: {result.CodeText}");
            }
        }

        // -----------------------------------------------------------------
        // Read the barcode with MinimalXDimension set to 0.5 pixels
        // -----------------------------------------------------------------
        int minimalCount = 0;
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 0.5f;
            var results = reader.ReadBarCodes();
            minimalCount = results.Length;
            foreach (var result in results)
            {
                Console.WriteLine($"MinimalXDimension detection: {result.CodeText}");
            }
        }

        // Output the summary of detection counts
        Console.WriteLine($"Barcodes detected (default): {defaultCount}");
        Console.WriteLine($"Barcodes detected (MinimalXDimension 0.5 px): {minimalCount}");
    }
}