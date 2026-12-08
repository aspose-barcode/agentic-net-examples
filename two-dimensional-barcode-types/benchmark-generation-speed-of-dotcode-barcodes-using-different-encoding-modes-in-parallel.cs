// Title: Benchmark DotCode barcode generation speed with different encoding modes
// Description: Demonstrates measuring the time required to generate DotCode barcodes using various encoding modes, executing the tests in parallel for performance comparison.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to work with the BarcodeGenerator class, configure DotCode encoding modes (Auto, Binary, ECI, Extended), and benchmark image creation. Developers often need to evaluate generation throughput when integrating barcode creation into high‑volume or real‑time systems; this snippet provides a reusable pattern for such performance testing.
// Prompt: Benchmark generation speed of DotCode barcodes using different encoding modes in parallel.
// Tags: dotcode, barcode, generation, benchmark, parallel, aspose.barcode, encoding-mode, png

using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Runs a parallel benchmark that generates DotCode barcodes using several encoding modes
/// and reports the elapsed time for each mode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the benchmark application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for generated barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "DotCodeBenchmark_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the encoding modes to test; each entry contains a friendly name and a delegate that creates a barcode
        var modes = new List<(string Name, Action<int, string>)>
        {
            ("Auto", (index, path) =>
            {
                // Auto mode lets the library choose the optimal encoding based on the input text
                using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "SampleText"))
                {
                    generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Auto;
                    generator.Save(path, BarCodeImageFormat.Png);
                }
            }),
            ("Binary", (index, path) =>
            {
                // Binary mode encodes raw byte data directly into the barcode
                byte[] data = { 0xFF, 0xFE, 0xFD, 0xFC, 0xFB, 0xFA, 0xF9 };
                using (var generator = new BarcodeGenerator(EncodeTypes.DotCode))
                {
                    generator.SetCodeText(data);
                    generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary;
                    generator.Save(path, BarCodeImageFormat.Png);
                }
            }),
            ("ECI", (index, path) =>
            {
                // ECI mode enables extended character set support via Extended Channel Interpretation
                using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "SampleText"))
                {
                    generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;
                    generator.Save(path, BarCodeImageFormat.Png);
                }
            }),
            ("Extended", (index, path) =>
            {
                // Extended mode provides a larger data capacity compared to the default mode
                using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "SampleText"))
                {
                    generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;
                    generator.Save(path, BarCodeImageFormat.Png);
                }
            })
        };

        // Number of barcodes to generate per encoding mode
        int barcodesPerMode = 5;

        // Thread‑safe collection to store benchmark results from parallel tasks
        var results = new ConcurrentBag<string>();

        // Execute the benchmark for each mode concurrently
        Parallel.ForEach(modes, modeInfo =>
        {
            var stopwatch = Stopwatch.StartNew();

            for (int i = 0; i < barcodesPerMode; i++)
            {
                string filePath = Path.Combine(tempFolder, $"{modeInfo.Name}_{i}.png");
                try
                {
                    // Invoke the delegate that creates the barcode image
                    modeInfo.Item2(i, filePath);
                }
                catch (Exception ex)
                {
                    // Log any generation errors without aborting the benchmark
                    Console.WriteLine($"Error generating {modeInfo.Name} barcode #{i}: {ex.Message}");
                }
            }

            stopwatch.Stop();
            results.Add($"{modeInfo.Name}: {stopwatch.ElapsedMilliseconds} ms for {barcodesPerMode} barcodes");
        });

        // Display the aggregated benchmark results
        Console.WriteLine("DotCode generation benchmark results:");
        foreach (var line in results)
        {
            Console.WriteLine(line);
        }

        // Attempt to clean up the temporary folder and its contents
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to delete temporary folder: {ex.Message}");
        }
    }
}