// Title: Benchmark recognition of stacked vs single linear barcodes
// Description: Demonstrates generating Code128 and DataBarStacked barcodes, then measuring recognition time for each type to assess performance.
// Category-Description: This example belongs to the Aspose.BarCode performance benchmarking category. It shows how to use BarcodeGenerator to create linear and stacked barcodes, BarCodeReader to decode them, and Stopwatch to measure execution time. Developers working on high‑throughput scanning solutions often need to compare algorithm scalability across different symbologies, making such benchmarks essential for optimization.
// Prompt: Benchmark recognition of stacked linear barcodes versus single barcodes to evaluate algorithm scalability.
// Tags: barcode, benchmark, performance, code128, databarstacked, recognition, aspose.barcode, stopwatch

using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Generates sample Code128 and DataBarStacked barcodes, then benchmarks their recognition speed.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates temporary barcode images, measures decoding time for each symbology, and outputs average timings.
    /// </summary>
    static void Main()
    {
        const int sampleCount = 5;

        // Create a unique temporary folder for generated barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeBenchmark_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        var singleBarcodes = new List<string>();
        var stackedBarcodes = new List<string>();

        // ------------------------------------------------------------
        // Generate sample barcodes (single linear and stacked linear)
        // ------------------------------------------------------------
        for (int i = 0; i < sampleCount; i++)
        {
            // ---- Single linear barcode (Code128) ----
            string code128Path = Path.Combine(tempFolder, $"code128_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, $"CODE128_{i}"))
            {
                generator.Save(code128Path, BarCodeImageFormat.Png);
            }
            singleBarcodes.Add(code128Path);

            // ---- Stacked linear barcode (DataBarStacked) ----
            // DataBarStacked requires a GS1-formatted codetext
            string databarPath = Path.Combine(tempFolder, $"databarstacked_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.DatabarStacked, "(01)12345678901231"))
            {
                generator.Save(databarPath, BarCodeImageFormat.Png);
            }
            stackedBarcodes.Add(databarPath);
        }

        // ------------------------------------------------------------
        // Benchmark recognition of single Code128 barcodes
        // ------------------------------------------------------------
        var singleStopwatch = Stopwatch.StartNew();
        foreach (var file in singleBarcodes)
        {
            if (!File.Exists(file))
                continue;

            using (var reader = new BarCodeReader(file, DecodeType.Code128))
            {
                var results = reader.ReadBarCodes();
                // Results are not processed; the call ensures decoding occurs.
            }
        }
        singleStopwatch.Stop();

        // ------------------------------------------------------------
        // Benchmark recognition of stacked DataBarStacked barcodes
        // ------------------------------------------------------------
        var stackedStopwatch = Stopwatch.StartNew();
        foreach (var file in stackedBarcodes)
        {
            if (!File.Exists(file))
                continue;

            using (var reader = new BarCodeReader(file, DecodeType.DatabarStacked))
            {
                var results = reader.ReadBarCodes();
            }
        }
        stackedStopwatch.Stop();

        // ------------------------------------------------------------
        // Output benchmark results
        // ------------------------------------------------------------
        Console.WriteLine($"Processed {singleBarcodes.Count} single Code128 barcodes in {singleStopwatch.ElapsedMilliseconds} ms");
        Console.WriteLine($"Average time per Code128 barcode: {singleStopwatch.ElapsedMilliseconds / (double)singleBarcodes.Count:F2} ms");
        Console.WriteLine($"Processed {stackedBarcodes.Count} stacked DataBarStacked barcodes in {stackedStopwatch.ElapsedMilliseconds} ms");
        Console.WriteLine($"Average time per DataBarStacked barcode: {stackedStopwatch.ElapsedMilliseconds / (double)stackedBarcodes.Count:F2} ms");

        // ------------------------------------------------------------
        // Cleanup temporary files and folder
        // ------------------------------------------------------------
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore any cleanup errors (e.g., files in use)
        }
    }
}