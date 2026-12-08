// Title: Code39 Barcode Generation and Recognition Speed Benchmark
// Description: Demonstrates generating Code39 barcodes, then measuring the time to read them using default and high‑performance quality settings.
// Category-Description: This example belongs to the Aspose.BarCode performance tuning category, showcasing how to use BarcodeGenerator for creating barcodes and BarCodeReader with QualitySettings to evaluate processing speed. Developers often need to benchmark different quality presets to optimize read performance in high‑throughput scenarios.
// Prompt: Configure the library to prioritize Code39 symbology and measure any change in overall processing speed.
// Tags: code39, barcode, benchmark, performance, generation, recognition, qualitysettings, png, aspose.barcode

using System;
using System.IO;
using System.Diagnostics;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating Code39 barcodes and benchmarking read performance with different quality settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample Code39 barcodes, measures reading time with default and high‑performance settings,
    /// outputs results, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for generated barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "Code39Benchmark_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Sample texts to encode as Code39 barcodes
        string[] texts = { "ABC123", "CODE39", "TEST001", "HELLO", "XYZ789" };
        string[] imagePaths = new string[texts.Length];

        // Generate Code39 barcode images and store their file paths
        for (int i = 0; i < texts.Length; i++)
        {
            string filePath = Path.Combine(tempFolder, $"code39_{i}.png");
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code39, texts[i]))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            imagePaths[i] = filePath;
        }

        // Measure reading time with default quality settings
        long defaultTicks = MeasureReadingTime(imagePaths, useHighPerformance: false);
        // Measure reading time with high‑performance preset
        long highPerfTicks = MeasureReadingTime(imagePaths, useHighPerformance: true);

        // Output benchmark results in milliseconds
        Console.WriteLine($"Reading time (default quality): {TimeSpan.FromTicks(defaultTicks).TotalMilliseconds:F2} ms");
        Console.WriteLine($"Reading time (high performance): {TimeSpan.FromTicks(highPerfTicks).TotalMilliseconds:F2} ms");

        // Clean up generated files and temporary folder
        foreach (var file in imagePaths)
        {
            if (File.Exists(file))
                File.Delete(file);
        }
        Directory.Delete(tempFolder, true);
    }

    /// <summary>
    /// Measures the total time required to read a set of barcode images.
    /// </summary>
    /// <param name="files">Array of image file paths containing barcodes.</param>
    /// <param name="useHighPerformance">If true, applies the HighPerformance quality preset.</param>
    /// <returns>Total elapsed ticks for reading all images.</returns>
    static long MeasureReadingTime(string[] files, bool useHighPerformance)
    {
        Stopwatch sw = new Stopwatch();
        sw.Start();

        // Iterate through each barcode image and read its contents
        foreach (string file in files)
        {
            BaseDecodeType decodeType = DecodeType.Code39;
            using (BarCodeReader reader = new BarCodeReader(file, decodeType))
            {
                if (useHighPerformance)
                {
                    // Apply a preset that favors speed over quality
                    reader.QualitySettings = QualitySettings.HighPerformance;
                }

                // Read all barcodes in the image
                BarCodeResult[] results = reader.ReadBarCodes();

                // Output decoded text for demonstration purposes (optional)
                foreach (BarCodeResult result in results)
                {
                    Console.WriteLine($"Decoded: {result.CodeText}");
                }
            }
        }

        sw.Stop();
        return sw.ElapsedTicks;
    }
}