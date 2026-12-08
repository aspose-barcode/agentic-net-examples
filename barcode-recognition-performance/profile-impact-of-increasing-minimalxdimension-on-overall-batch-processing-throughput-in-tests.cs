// Title: Batch barcode processing throughput test with varying MinimalXDimension
// Description: Demonstrates how changing the MinimalXDimension setting influences the speed of reading multiple Code128 barcodes in a batch.
// Category-Description: This example belongs to the Aspose.BarCode performance testing category. It showcases the use of BarcodeGenerator for creating test images, BarCodeReader with QualitySettings (XDimensionMode and MinimalXDimension) for decoding, and Stopwatch for measuring throughput. Developers often need to benchmark decoding settings to optimize batch processing scenarios such as inventory scans or high‑volume document workflows.
// Prompt: Profile the impact of increasing MinimalXDimension on overall batch processing throughput in tests.
// Tags: barcode symbology, performance, batch processing, minimalxdimension, aspose.barcode, code128, .net

using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates batch processing of Code128 barcodes while profiling the effect of different MinimalXDimension settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, reads them with varying MinimalXDimension values, and reports throughput.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the test
        string tempFolder = Path.Combine(Path.GetTempPath(), "BatchTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate sample barcode images
        List<string> barcodeFiles = new List<string>();
        for (int i = 1; i <= 5; i++)
        {
            string codeText = $"Test{i:D3}";
            string filePath = Path.Combine(tempFolder, $"barcode_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Save each barcode as a PNG file
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles.Add(filePath);
        }

        // Define MinimalXDimension values to test
        float[] minimalXDimensions = new float[] { 1f, 2f, 3f };

        Console.WriteLine($"Batch processing throughput test in folder: {tempFolder}");
        Console.WriteLine();

        // Iterate over each MinimalXDimension setting
        foreach (float minXDim in minimalXDimensions)
        {
            Stopwatch sw = Stopwatch.StartNew(); // Start timing
            int totalBarcodesRead = 0;

            // Process each generated barcode file
            foreach (string file in barcodeFiles)
            {
                if (!File.Exists(file))
                {
                    Console.WriteLine($"File not found: {file}");
                    continue;
                }

                try
                {
                    // Set up reader for Code128 symbology
                    BaseDecodeType decodeType = DecodeType.Code128;
                    using (var reader = new BarCodeReader(file, decodeType))
                    {
                        // Apply quality settings for this test iteration
                        reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
                        reader.QualitySettings.MinimalXDimension = minXDim;

                        // Read all barcodes in the image
                        BarCodeResult[] results = reader.ReadBarCodes();
                        totalBarcodesRead += results.Length;
                    }
                }
                catch (ArgumentException ex) when (ex.Message.Contains("Image loading failed"))
                {
                    // Skip files that cannot be loaded as images
                    Console.WriteLine($"Skipping unreadable file: {file}");
                }
            }

            sw.Stop(); // Stop timing

            double seconds = sw.Elapsed.TotalSeconds;
            double throughput = seconds > 0 ? totalBarcodesRead / seconds : 0;

            // Output results for the current MinimalXDimension
            Console.WriteLine($"MinimalXDimension = {minXDim}");
            Console.WriteLine($"  Barcodes processed: {totalBarcodesRead}");
            Console.WriteLine($"  Time elapsed (s): {seconds:F3}");
            Console.WriteLine($"  Throughput (barcodes/sec): {throughput:F2}");
            Console.WriteLine();
        }

        // Cleanup temporary files and folder
        try
        {
            foreach (string file in barcodeFiles)
            {
                if (File.Exists(file))
                    File.Delete(file);
            }
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}