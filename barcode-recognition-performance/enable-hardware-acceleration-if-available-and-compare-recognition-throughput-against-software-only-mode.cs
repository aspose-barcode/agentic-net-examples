// Title: Barcode Recognition Throughput Benchmark with Hardware Acceleration
// Description: Demonstrates how to enable hardware‑accelerated processing in Aspose.BarCode and compares its barcode recognition throughput against a software‑only single‑core configuration.
// Category-Description: This example belongs to the Aspose.BarCode performance tuning category, showcasing the use of BarCodeReader.ProcessorSettings to control core utilization and threading. Developers often need to evaluate hardware acceleration for high‑volume scanning scenarios, measuring throughput for different processor configurations. The snippet illustrates generating sample barcodes, configuring processor settings, and benchmarking recognition speed.
// Prompt: Enable hardware acceleration if available and compare recognition throughput against software‑only mode.
// Tags: barcode, code128, performance, throughput, hardware-acceleration, software-only, barcodereader, processor-settings, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates hardware‑accelerated barcode recognition throughput benchmarking using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, runs software‑only and hardware‑accelerated benchmarks, and outputs throughput comparison.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for generated barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeBenchmark_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate sample barcode images (Code128) and collect their file paths
        List<string> barcodeFiles = new List<string>();
        for (int i = 0; i < 5; i++)
        {
            string codeText = "Sample" + i;
            string filePath = Path.Combine(tempFolder, $"barcode_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles.Add(filePath);
        }

        // Benchmark software‑only (single‑core) mode
        ConfigureProcessorSettings(useAllCores: false, cores: 1, maxThreads: 1);
        double softwareThroughput = BenchmarkReading(barcodeFiles, "Software‑Only");

        // Benchmark hardware‑accelerated (multicore) mode
        int coreCount = Environment.ProcessorCount;
        ConfigureProcessorSettings(useAllCores: true, cores: coreCount, maxThreads: coreCount * 2);
        double hardwareThroughput = BenchmarkReading(barcodeFiles, "Hardware‑Accelerated");

        // Output comparison of throughput results
        Console.WriteLine();
        Console.WriteLine($"Throughput (barcodes/second):");
        Console.WriteLine($"  Software‑Only      : {softwareThroughput:F2}");
        Console.WriteLine($"  Hardware‑Accelerated: {hardwareThroughput:F2}");

        // Clean up temporary files and folder
        foreach (var file in barcodeFiles)
        {
            try { File.Delete(file); } catch { }
        }
        try { Directory.Delete(tempFolder, true); } catch { }
    }

    /// <summary>
    /// Configures the processor settings used by BarCodeReader for threading and core utilization.
    /// </summary>
    /// <param name="useAllCores">If true, allows the reader to use all available cores.</param>
    /// <param name="cores">Number of cores to restrict the reader to when <paramref name="useAllCores"/> is false.</param>
    /// <param name="maxThreads">Maximum number of additional threads the reader may spawn.</param>
    static void ConfigureProcessorSettings(bool useAllCores, int cores, int maxThreads)
    {
        BarCodeReader.ProcessorSettings.UseAllCores = useAllCores;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = cores;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = maxThreads;
    }

    /// <summary>
    /// Benchmarks barcode reading for a collection of image files and returns the processing throughput.
    /// </summary>
    /// <param name="files">List of barcode image file paths to process.</param>
    /// <param name="modeName">Descriptive name of the current benchmark mode (e.g., "Software‑Only").</param>
    /// <returns>Throughput measured in barcodes per second.</returns>
    static double BenchmarkReading(List<string> files, string modeName)
    {
        Stopwatch sw = new Stopwatch();
        sw.Start();

        foreach (string file in files)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                continue;
            }

            try
            {
                // Initialize reader for all supported barcode types
                using (var reader = new BarCodeReader(file, DecodeType.AllSupportedTypes))
                {
                    // Iterate through all detected barcodes to ensure full processing
                    foreach (var result in reader.ReadBarCodes())
                    {
                        string text = result.CodeText;
                        string type = result.CodeTypeName;
                        // Optional: output each result (commented out to keep benchmark clean)
                        // Console.WriteLine($"{type}: {text}");
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Failed to load image '{file}': {ex.Message}");
            }
        }

        sw.Stop();
        double seconds = sw.Elapsed.TotalSeconds;
        double throughput = files.Count / (seconds > 0 ? seconds : 1);
        Console.WriteLine($"{modeName} mode: Processed {files.Count} barcodes in {seconds:F2} seconds.");
        return throughput;
    }
}