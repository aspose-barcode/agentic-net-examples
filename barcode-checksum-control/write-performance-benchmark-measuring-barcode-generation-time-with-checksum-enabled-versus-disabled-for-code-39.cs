// Title: Benchmark Code 39 barcode generation with and without checksum
// Description: Demonstrates measuring the time required to generate Code 39 barcodes using Aspose.BarCode, comparing checksum disabled versus enabled.
// Category-Description: This example belongs to the Aspose.BarCode performance benchmarking category, illustrating how to use BarcodeGenerator, EncodeTypes, and barcode parameters such as IsChecksumEnabled. Developers often need to evaluate generation speed when toggling features like checksum for high‑throughput scenarios, and this snippet shows a simple loop‑based timing approach suitable for CI or profiling tools.
// Prompt: Write a performance benchmark measuring barcode generation time with checksum enabled versus disabled for Code 39.
// Tags: code39, checksum, performance, benchmark, barcode generation, aspose.barcode, png

using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Contains the entry point for the barcode generation benchmark.
/// </summary>
class Program
{
    /// <summary>
    /// Generates Code 39 barcodes repeatedly to compare generation time with checksum disabled and enabled.
    /// </summary>
    static void Main()
    {
        const string codeText = "CODE39";
        const int iterations = 5;

        // Create a temporary folder to store generated barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "Code39Benchmark_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // -------------------- Checksum disabled --------------------
        var stopwatch = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            // Build output file path for the current iteration
            string outPath = Path.Combine(tempFolder, $"code39_no_checksum_{i}.png");
            // Generate barcode with checksum disabled
            GenerateBarcode(codeText, EnableChecksum.No, outPath);
        }
        stopwatch.Stop();
        Console.WriteLine($"Checksum disabled: {stopwatch.ElapsedMilliseconds} ms for {iterations} iterations");

        // -------------------- Checksum enabled --------------------
        stopwatch.Restart();
        for (int i = 0; i < iterations; i++)
        {
            // Build output file path for the current iteration
            string outPath = Path.Combine(tempFolder, $"code39_checksum_{i}.png");
            // Generate barcode with checksum enabled
            GenerateBarcode(codeText, EnableChecksum.Yes, outPath);
        }
        stopwatch.Stop();
        Console.WriteLine($"Checksum enabled: {stopwatch.ElapsedMilliseconds} ms for {iterations} iterations");
    }

    /// <summary>
    /// Generates a Code 39 barcode image using the specified checksum setting and saves it to the given path.
    /// </summary>
    /// <param name="text">The text to encode in the barcode.</param>
    /// <param name="checksumSetting">Whether to enable checksum calculation.</param>
    /// <param name="outputPath">File system path where the PNG image will be saved.</param>
    static void GenerateBarcode(string text, EnableChecksum checksumSetting, string outputPath)
    {
        // Initialize the barcode generator for Code 39 Full ASCII symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, text))
        {
            // Apply the checksum setting
            generator.Parameters.Barcode.IsChecksumEnabled = checksumSetting;

            // Render the barcode to a memory stream in PNG format
            using (var stream = new MemoryStream())
            {
                generator.Save(stream, BarCodeImageFormat.Png);

                // Write the memory stream contents to the target file
                using (var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    stream.Position = 0;
                    stream.CopyTo(fileStream);
                }
            }
        }
    }
}