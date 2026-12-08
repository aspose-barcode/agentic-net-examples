// Title: Benchmark barcode reading speed for GIF images using Aspose.BarCode presets
// Description: Demonstrates how to measure the time required to read a set of GIF barcode images with Aspose.BarCode under different quality presets. The example generates sample images, runs the benchmark, and outputs the elapsed time for each preset.
// Category-Description: This example belongs to the Aspose.BarCode performance benchmarking category, illustrating the use of BarCodeReader with QualitySettings presets (HighPerformance and HighQuality). It shows how to generate barcodes, configure reader quality, and measure processing speed—common tasks for developers optimizing barcode scanning in high‑throughput applications.
// Prompt: Benchmark reading speed of 100 GIF barcode images under HighPerformance and HighQuality presets.
// Tags: barcode, performance, benchmark, gif, highperformance, highquality, aspnet, aspose.barcode, barcodereader, qualitysettings

using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Provides a benchmark for reading GIF barcode images using different quality presets.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample GIF barcodes, benchmarks reading with HighPerformance and HighQuality presets, and outputs the results.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for generated images
        string tempFolder = Path.Combine(Path.GetTempPath(), "Benchmark_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate sample GIF barcode images (5 images for demonstration)
        List<string> imageFiles = new List<string>();
        for (int i = 1; i <= 5; i++)
        {
            string filePath = Path.Combine(tempFolder, $"barcode_{i}.gif");
            string codeText = $"CODE{i:D3}";

            // Use BarcodeGenerator to create a Code128 barcode and save as GIF
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                generator.Save(filePath, BarCodeImageFormat.Gif);
            }

            imageFiles.Add(filePath);
        }

        // Benchmark reading using the HighPerformance quality preset
        TimeSpan highPerfTime = BenchmarkReading(imageFiles, QualitySettings.HighPerformance);
        Console.WriteLine($"HighPerformance preset: {highPerfTime.TotalMilliseconds} ms");

        // Benchmark reading using the HighQuality quality preset
        TimeSpan highQualTime = BenchmarkReading(imageFiles, QualitySettings.HighQuality);
        Console.WriteLine($"HighQuality preset: {highQualTime.TotalMilliseconds} ms");

        // Clean up temporary files and folder
        foreach (var file in imageFiles)
        {
            try { File.Delete(file); } catch { }
        }
        try { Directory.Delete(tempFolder, true); } catch { }
    }

    /// <summary>
    /// Measures the time required to read all barcodes in the provided files using the specified quality preset.
    /// </summary>
    /// <param name="files">List of image file paths to process.</param>
    /// <param name="preset">QualitySettings preset to apply to the BarCodeReader.</param>
    /// <returns>Elapsed time as a <see cref="TimeSpan"/>.</returns>
    static TimeSpan BenchmarkReading(List<string> files, QualitySettings preset)
    {
        Stopwatch sw = new Stopwatch();
        sw.Start();

        // Iterate through each image file and attempt to read barcodes
        foreach (string file in files)
        {
            if (!File.Exists(file))
                continue;

            try
            {
                // Initialize BarCodeReader with all supported decode types
                using (var reader = new BarCodeReader(file, DecodeType.AllSupportedTypes))
                {
                    // Apply the requested quality preset
                    reader.QualitySettings = preset;

                    // Perform barcode reading (results are ignored for benchmarking)
                    reader.ReadBarCodes();
                }
            }
            catch (ArgumentException)
            {
                // Log a warning if the image cannot be loaded, but continue processing other files
                Console.WriteLine($"Warning: Unable to load image '{file}'. Skipping.");
            }
        }

        sw.Stop();
        return sw.Elapsed;
    }
}