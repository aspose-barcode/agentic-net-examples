// Title: Barcode Recognition Performance Benchmark Using ProcessorSettings
// Description: Demonstrates measuring recognition speed of Code128 barcodes with single‑thread and multi‑thread configurations.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, showcasing how to configure ProcessorSettings for optimal performance. It uses BarCodeReader, ProcessorSettings, and BarcodeGenerator to generate and read barcodes. Typical use cases include high‑throughput scanning applications where developers need to balance CPU usage and latency.
// Prompt: Write a benchmark comparing performance when ProcessorSettings.MaxAdditionalAllowedThreads is zero (single‑thread) versus greater than zero.
// Tags: barcode symbology, recognition, performance, multithreading, aspose.barcode, processorsettings, code128, benchmark

using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Provides a simple benchmark that compares barcode recognition performance
/// using different ProcessorSettings thread configurations.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, runs single‑ and multi‑thread benchmarks,
    /// and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for sample barcodes
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeBenchmark_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate a set of sample barcode images
        List<string> barcodeFiles = GenerateSampleBarcodes(tempFolder, 5);

        // Benchmark single‑thread recognition
        RunBenchmark("Single‑thread", () =>
        {
            // Configure ProcessorSettings for single‑thread execution
            BarCodeReader.ProcessorSettings.UseAllCores = false;
            BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 1;
            BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 0;
        }, barcodeFiles);

        // Benchmark multi‑thread recognition
        RunBenchmark("Multi‑thread", () =>
        {
            // Configure ProcessorSettings to use all cores and allow extra threads
            BarCodeReader.ProcessorSettings.UseAllCores = true;
            BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = Environment.ProcessorCount * 2;
        }, barcodeFiles);

        // Clean up temporary files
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
    /// Generates a specified number of Code128 barcode images in the given folder.
    /// </summary>
    /// <param name="folder">The folder where barcode images will be saved.</param>
    /// <param name="count">The number of barcode images to generate.</param>
    /// <returns>A list of file paths to the generated barcode images.</returns>
    static List<string> GenerateSampleBarcodes(string folder, int count)
    {
        var files = new List<string>();
        for (int i = 1; i <= count; i++)
        {
            string codeText = "Sample" + i;
            string filePath = Path.Combine(folder, $"barcode_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Save the barcode as a PNG image
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            files.Add(filePath);
        }
        return files;
    }

    /// <summary>
    /// Executes a benchmark for barcode recognition using the provided configuration.
    /// </summary>
    /// <param name="description">A label describing the benchmark scenario.</param>
    /// <param name="configureSettings">An action that configures ProcessorSettings before the run.</param>
    /// <param name="files">The list of barcode image files to process.</param>
    static void RunBenchmark(string description, Action configureSettings, List<string> files)
    {
        // Apply the specific ProcessorSettings configuration
        configureSettings();

        Stopwatch watch = Stopwatch.StartNew();
        int totalFound = 0;

        // Process each barcode file sequentially
        foreach (string file in files)
        {
            using (var reader = new BarCodeReader(file, DecodeType.Code128))
            {
                // Perform recognition
                reader.ReadBarCodes();
                totalFound += reader.FoundCount;
            }
        }

        watch.Stop();
        // Output benchmark results
        Console.WriteLine($"{description}: Barcodes read {totalFound}, Recognition time {watch.ElapsedMilliseconds} ms");
    }
}