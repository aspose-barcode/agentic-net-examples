// Title: Benchmarking Barcode Reading Performance with AllowIncorrectBarcodes Setting
// Description: Demonstrates how to measure the time difference when the AllowIncorrectBarcodes quality setting is toggled while reading Code128 barcodes.
// Category-Description: This example belongs to the Aspose.BarCode reading and generation category. It showcases the use of BarcodeGenerator, BarCodeReader, and QualitySettings to create barcode images, read them, and adjust validation behavior. Developers often need to benchmark scanning throughput or optimize recognition settings for high‑volume scenarios; this snippet provides a reusable pattern for such performance tests.
// Prompt: Benchmark the time saved by disabling AllowIncorrectBarcodes in a high‑throughput scanning scenario.
// Tags: barcode symbology, performance, benchmark, allowincorrectbarcodes, code128, reading, generation, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Provides a simple benchmark to compare barcode reading times with different AllowIncorrectBarcodes settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, runs benchmarks, and outputs elapsed times.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for generated barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "Benchmark_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate sample barcode images (Code128) and store their file paths
        List<string> barcodeFiles = new List<string>();
        for (int i = 0; i < 5; i++)
        {
            string filePath = Path.Combine(tempFolder, $"barcode_{i}.png");
            string codeText = $"Test{i}";
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Save each barcode as a PNG image
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles.Add(filePath);
        }

        // Benchmark reading with AllowIncorrectBarcodes set to false (strict validation)
        long timeWithout = BenchmarkReading(barcodeFiles, false);
        Console.WriteLine($"Reading time with AllowIncorrectBarcodes = false: {timeWithout} ms");

        // Benchmark reading with AllowIncorrectBarcodes set to true (lenient validation)
        long timeWith = BenchmarkReading(barcodeFiles, true);
        Console.WriteLine($"Reading time with AllowIncorrectBarcodes = true: {timeWith} ms");

        // Clean up temporary files and folder
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore cleanup errors (e.g., files in use)
        }
    }

    /// <summary>
    /// Measures the time required to read a collection of barcode images using the specified AllowIncorrectBarcodes setting.
    /// </summary>
    /// <param name="files">List of image file paths containing barcodes.</param>
    /// <param name="allowIncorrect">If true, the reader tolerates incorrect barcodes; otherwise, it validates strictly.</param>
    /// <returns>Elapsed time in milliseconds.</returns>
    static long BenchmarkReading(List<string> files, bool allowIncorrect)
    {
        Stopwatch sw = new Stopwatch();
        sw.Start();

        foreach (string file in files)
        {
            if (!File.Exists(file))
                continue;

            // Initialize a reader for Code128 barcodes
            using (var reader = new BarCodeReader(file, DecodeType.Code128))
            {
                // Apply the quality setting for this benchmark iteration
                reader.QualitySettings.AllowIncorrectBarcodes = allowIncorrect;
                try
                {
                    // Read all barcodes from the image
                    BarCodeResult[] results = reader.ReadBarCodes();

                    // Simulate processing each result (no-op)
                    foreach (BarCodeResult result in results)
                    {
                        string text = result.CodeText;      // Access code text
                        string type = result.CodeTypeName; // Access barcode type name
                    }
                }
                catch (ArgumentException)
                {
                    // Skip files that cannot be loaded as images
                }
            }
        }

        sw.Stop();
        return sw.ElapsedMilliseconds;
    }
}