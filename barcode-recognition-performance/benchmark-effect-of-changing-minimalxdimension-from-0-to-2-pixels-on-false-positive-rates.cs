// Title: Benchmark MinimalXDimension impact on false positive barcode detection
// Description: Demonstrates how changing the MinimalXDimension setting from 0 to 2 pixels influences false positive rates when scanning non‑barcode images using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition performance category. It shows how to configure QualitySettings (XDimensionMode and MinimalXDimension) of BarCodeReader, generate test images, and measure false positives. Developers working with barcode detection tuning, image preprocessing, or benchmarking recognition accuracy will find this pattern useful.
// Prompt: Benchmark the effect of changing MinimalXDimension from 0 to 2 pixels on false positive rates.
// Tags: barcode, minimalxdimension, false positive, benchmark, aspose.barcode, barcode recognition, image generation

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates benchmarking false positive rates when varying MinimalXDimension in barcode recognition.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates barcode and noise images, runs benchmarks with different MinimalXDimension values, and outputs results.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for test images
        string tempFolder = Path.Combine(Path.GetTempPath(), "Benchmark_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Prepare collections to hold file paths for barcode and non‑barcode images
        List<string> barcodeFiles = new List<string>();
        List<string> nonBarcodeFiles = new List<string>();

        // Generate barcode images (Code128) and store their paths
        for (int i = 0; i < 5; i++)
        {
            string filePath = Path.Combine(tempFolder, $"barcode_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, $"Test{i}"))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles.Add(filePath);
        }

        // Generate non‑barcode images (plain white background with random black lines) and store their paths
        Random rnd = new Random();
        for (int i = 0; i < 5; i++)
        {
            string filePath = Path.Combine(tempFolder, $"noise_{i}.png");
            using (var bitmap = new Bitmap(300, 150))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.White);
                    using (var pen = new Pen(Color.Black))
                    {
                        for (int j = 0; j < 10; j++)
                        {
                            int x1 = rnd.Next(bitmap.Width);
                            int y1 = rnd.Next(bitmap.Height);
                            int x2 = rnd.Next(bitmap.Width);
                            int y2 = rnd.Next(bitmap.Height);
                            graphics.DrawLine(pen, x1, y1, x2, y2);
                        }
                    }
                }
                bitmap.Save(filePath, ImageFormat.Png);
            }
            nonBarcodeFiles.Add(filePath);
        }

        // Benchmark false positives with MinimalXDimension set to 0 pixels
        int falsePositivesZero = BenchmarkFalsePositives(nonBarcodeFiles, 0f);
        // Benchmark false positives with MinimalXDimension set to 2 pixels
        int falsePositivesTwo = BenchmarkFalsePositives(nonBarcodeFiles, 2f);

        // Output benchmark results
        Console.WriteLine($"MinimalXDimension = 0  => False Positives: {falsePositivesZero}");
        Console.WriteLine($"MinimalXDimension = 2  => False Positives: {falsePositivesTwo}");

        // Clean up temporary files and folder
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }

    /// <summary>
    /// Measures how many non‑barcode images are incorrectly recognized as barcodes using a specific MinimalXDimension.
    /// </summary>
    /// <param name="imageFiles">List of image file paths to test.</param>
    /// <param name="minimalXDimension">The MinimalXDimension value (in pixels) to apply.</param>
    /// <returns>The count of false positive detections.</returns>
    static int BenchmarkFalsePositives(List<string> imageFiles, float minimalXDimension)
    {
        int falsePositives = 0;
        BaseDecodeType decodeType = DecodeType.Code128;

        foreach (string file in imageFiles)
        {
            using (var reader = new BarCodeReader(file, decodeType))
            {
                // Configure reader to use MinimalXDimension mode with the specified value
                reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
                reader.QualitySettings.MinimalXDimension = minimalXDimension;

                // Attempt to read barcodes; any result indicates a false positive
                BarCodeResult[] results = reader.ReadBarCodes();
                if (results.Length > 0)
                {
                    falsePositives++;
                }
            }
        }

        return falsePositives;
    }
}