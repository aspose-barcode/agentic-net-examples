// Title: Barcode reading performance comparison between HighPerformance and MaxQuality presets
// Description: Demonstrates how to generate sample Code128 barcodes, then measures the time required to read them using Aspose.BarCode's HighPerformance and MaxQuality quality settings.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showcasing the use of BarcodeGenerator, BarCodeReader, and QualitySettings. Developers often need to evaluate the trade‑off between speed and accuracy when scanning barcodes; this snippet measures CPU time for two preset configurations, helping decide which preset fits their performance requirements. Ideal for performance testing, benchmarking, and CI validation of barcode processing pipelines.
// Prompt: Compare CPU usage between HighPerformance and MaxQuality presets using Stopwatch timing measurements.
// Tags: barcode, code128, performance, qualitysettings, generation, recognition, aspose.barcode

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates measuring barcode reading performance using different quality presets.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, measures reading time with HighPerformance and MaxQuality presets, and outputs the results.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodePerf_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        var imagePaths = new List<string>();

        // Generate sample barcode images (Code128)
        for (int i = 1; i <= 5; i++)
        {
            string codeText = $"CODE{i}";
            string filePath = Path.Combine(tempFolder, $"barcode_{i}.png");

            // Use BarcodeGenerator to create a PNG image for each code text
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }

            imagePaths.Add(filePath);
        }

        // Measure reading time with HighPerformance preset
        long highPerfTime = MeasureReadingTime(imagePaths, DecodeType.Code128, QualitySettings.HighPerformance);
        Console.WriteLine($"HighPerformance reading time: {highPerfTime} ms");

        // Measure reading time with MaxQuality preset
        long maxQualityTime = MeasureReadingTime(imagePaths, DecodeType.Code128, QualitySettings.MaxQuality);
        Console.WriteLine($"MaxQuality reading time: {maxQualityTime} ms");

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
    /// Measures the total elapsed time required to read a collection of barcode images using the specified decode type and quality preset.
    /// </summary>
    /// <param name="files">List of file paths to barcode images.</param>
    /// <param name="decodeType">The barcode symbology to decode.</param>
    /// <param name="preset">QualitySettings preset that controls the trade‑off between speed and accuracy.</param>
    /// <returns>Total elapsed time in milliseconds.</returns>
    static long MeasureReadingTime(List<string> files, BaseDecodeType decodeType, QualitySettings preset)
    {
        var stopwatch = Stopwatch.StartNew();

        // Iterate through each image and perform recognition
        foreach (string file in files)
        {
            using (var reader = new BarCodeReader(file, decodeType))
            {
                // Apply the selected quality preset before reading
                reader.QualitySettings = preset;

                // ReadBarCodes returns an array; we just invoke it to perform the recognition
                reader.ReadBarCodes();
            }
        }

        stopwatch.Stop();
        return stopwatch.ElapsedMilliseconds;
    }
}