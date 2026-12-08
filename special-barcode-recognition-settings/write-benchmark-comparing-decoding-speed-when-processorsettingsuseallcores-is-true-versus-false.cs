// Title: Barcode decoding speed benchmark with Aspose.BarCode
// Description: Demonstrates how to measure decoding performance using Aspose.BarCode by comparing single‑threaded and multi‑threaded processor settings.
// Category-Description: This example belongs to the Aspose.BarCode decoding performance category. It shows how to configure BarCodeReader.ProcessorSettings, generate sample Code128 barcodes, and benchmark the ReadBarCodes method. Developers working with high‑volume barcode scanning can use these patterns to evaluate threading options and optimize throughput.
// Prompt: Write a benchmark comparing decoding speed when ProcessorSettings.UseAllCores is true versus false.
// Tags: barcode, decoding, benchmark, multithreading, code128, aspose.barcode, processorsettings

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates benchmarking barcode decoding speed with different processor core settings using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, runs decoding benchmarks for single‑thread and all‑core modes, and outputs elapsed times.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for generated barcodes
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeBenchmark_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        var imagePaths = new List<string>();

        // Generate sample barcode images (Code128) and store their file paths
        for (int i = 0; i < 5; i++)
        {
            string codeText = "Test" + i;
            string filePath = Path.Combine(tempFolder, $"barcode_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            imagePaths.Add(filePath);
        }

        // Benchmark decoding using a single thread (UseAllCores = false)
        long singleThreadTime = BenchmarkDecoding(imagePaths, false);
        Console.WriteLine($"Decoding time (single thread): {singleThreadTime} ms");

        // Benchmark decoding using all available cores (UseAllCores = true)
        long multiThreadTime = BenchmarkDecoding(imagePaths, true);
        Console.WriteLine($"Decoding time (all cores): {multiThreadTime} ms");

        // Clean up temporary barcode image files
        foreach (var path in imagePaths)
        {
            try
            {
                File.Delete(path);
            }
            catch
            {
                // Ignore any deletion errors
            }
        }

        // Remove the temporary folder
        try
        {
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignore any deletion errors
        }
    }

    /// <summary>
    /// Measures the time required to decode a collection of barcode images with the specified core usage setting.
    /// </summary>
    /// <param name="imagePaths">List of file paths to barcode images.</param>
    /// <param name="useAllCores">If true, the decoder will utilize all processor cores; otherwise, it will run on a single thread.</param>
    /// <returns>Elapsed time in milliseconds.</returns>
    static long BenchmarkDecoding(List<string> imagePaths, bool useAllCores)
    {
        // Configure processor settings for the BarCodeReader
        BarCodeReader.ProcessorSettings.UseAllCores = useAllCores;
        // Reset optional settings to defaults
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 0;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 0;

        BaseDecodeType decodeType = DecodeType.Code128;
        var stopwatch = Stopwatch.StartNew();

        // Decode each image sequentially
        foreach (var path in imagePaths)
        {
            if (!File.Exists(path))
                continue;

            using (var reader = new BarCodeReader(path, decodeType))
            {
                try
                {
                    reader.ReadBarCodes();
                }
                catch (ArgumentException)
                {
                    // Skip files that cannot be loaded as images
                }
            }
        }

        stopwatch.Stop();
        return stopwatch.ElapsedMilliseconds;
    }
}