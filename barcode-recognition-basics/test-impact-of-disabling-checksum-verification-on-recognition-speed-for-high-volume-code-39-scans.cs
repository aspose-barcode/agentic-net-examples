// Title: Benchmark Code 39 checksum validation impact on recognition speed
// Description: Demonstrates generating a set of Code 39 barcodes, then measuring the time required to read them with checksum validation enabled and disabled. Shows how disabling checksum can affect performance in high‑volume scanning scenarios.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition performance category. It illustrates using BarcodeGenerator to create barcodes and BarCodeReader with BarcodeSettings.ChecksumValidation to control checksum verification. Typical use cases include optimizing scan throughput for large batches of Code 39 symbols where checksum validation may be optional. Developers often need to benchmark and decide whether to enable checksum checks for speed versus data integrity.
// Prompt: Test impact of disabling checksum verification on recognition speed for high‑volume Code 39 scans.
// Tags: code39, checksum, performance, benchmark, barcode generation, barcode recognition, aspose.barcode

using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a small set of Code 39 barcodes and benchmarks the recognition time
/// with checksum validation turned on and off. Useful for evaluating the performance
/// impact of checksum verification in high‑volume scanning scenarios.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary barcode images, runs two
    /// recognition benchmarks (checksum on/off), outputs the elapsed times,
    /// and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Number of barcodes to generate for the benchmark
        const int barcodeCount = 5;

        // Create a unique temporary folder to store generated barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "Code39Benchmark_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Store file paths of generated barcodes
        List<string> barcodeFiles = new List<string>();

        // Generate barcode images
        for (int i = 0; i < barcodeCount; i++)
        {
            string codeText = "CODE" + i;
            string filePath = Path.Combine(tempFolder, $"code39_{i}.png");

            // Create a Code 39 barcode with checksum enabled
            using (var generator = new BarcodeGenerator(EncodeTypes.Code39, codeText))
            {
                generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;
                generator.Save(filePath, BarCodeImageFormat.Png);
            }

            barcodeFiles.Add(filePath);
        }

        // Benchmark recognition with checksum validation ON
        Stopwatch swOn = new Stopwatch();
        swOn.Start();
        foreach (string file in barcodeFiles)
        {
            using (var reader = new BarCodeReader(file, DecodeType.Code39))
            {
                // Enable checksum verification
                reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;

                // Iterate through all detected barcodes (no further processing needed)
                foreach (var result in reader.ReadBarCodes())
                {
                    // Intentionally left blank
                }
            }
        }
        swOn.Stop();

        // Benchmark recognition with checksum validation OFF
        Stopwatch swOff = new Stopwatch();
        swOff.Start();
        foreach (string file in barcodeFiles)
        {
            using (var reader = new BarCodeReader(file, DecodeType.Code39))
            {
                // Disable checksum verification
                reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

                // Iterate through all detected barcodes (no further processing needed)
                foreach (var result in reader.ReadBarCodes())
                {
                    // Intentionally left blank
                }
            }
        }
        swOff.Stop();

        // Output benchmark results
        Console.WriteLine($"Processed {barcodeCount} Code39 barcodes.");
        Console.WriteLine($"Checksum Validation ON  : {swOn.ElapsedMilliseconds} ms");
        Console.WriteLine($"Checksum Validation OFF : {swOff.ElapsedMilliseconds} ms");

        // Cleanup generated files and temporary folder
        foreach (var file in barcodeFiles)
        {
            try { File.Delete(file); } catch { }
        }
        try { Directory.Delete(tempFolder, true); } catch { }
    }
}