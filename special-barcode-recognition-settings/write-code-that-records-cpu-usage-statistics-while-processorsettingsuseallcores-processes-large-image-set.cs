// Title: Barcode Generation and Multithreaded Recognition with CPU Usage Measurement
// Description: Demonstrates generating a set of Code128 barcode images, recognizing them using all available CPU cores, and recording both CPU time and elapsed wall‑clock time.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and ProcessorSettings for configuring multithreaded processing. Typical use cases include bulk barcode processing, performance benchmarking, and resource‑usage monitoring in .NET applications that handle large image collections.
// Prompt: Write code that records CPU usage statistics while ProcessorSettings.UseAllCores processes a large image set.
// Tags: barcode generation, barcode recognition, multithreading, cpu usage, aspose.barcode, code128, png, .net

using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Generates a small set of barcode images, reads them using all CPU cores,
/// and reports CPU time and elapsed wall‑clock time.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary barcode files, processes them,
    /// measures performance, and cleans up resources.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate a small set of barcode images (Code128, PNG)
        int sampleCount = 5;
        var barcodeFiles = new List<string>();
        for (int i = 0; i < sampleCount; i++)
        {
            string filePath = Path.Combine(tempFolder, $"barcode_{i}.png");
            string codeText = $"CODE{i + 1}";
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles.Add(filePath);
        }

        // Enable multithreaded recognition using all available cores
        BarCodeReader.ProcessorSettings.UseAllCores = true;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = Environment.ProcessorCount * 2;

        // Record CPU usage and elapsed time while reading the barcodes
        using (var process = Process.GetCurrentProcess())
        {
            TimeSpan cpuBefore = process.TotalProcessorTime;
            Stopwatch watch = Stopwatch.StartNew();

            foreach (string file in barcodeFiles)
            {
                if (!File.Exists(file))
                    continue;

                // Read barcodes from the current image file
                using (var reader = new BarCodeReader(file, DecodeType.Code128))
                {
                    reader.ReadBarCodes();

                    // Output each detected barcode
                    foreach (var result in reader.FoundBarCodes)
                    {
                        Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                    }
                }
            }

            watch.Stop();
            TimeSpan cpuAfter = process.TotalProcessorTime;
            TimeSpan cpuUsed = cpuAfter - cpuBefore;

            // Display performance metrics
            Console.WriteLine($"Total elapsed time: {watch.ElapsedMilliseconds} ms");
            Console.WriteLine($"CPU time used: {cpuUsed.TotalMilliseconds} ms");
        }

        // Clean up generated files and folder
        foreach (string file in barcodeFiles)
        {
            try { File.Delete(file); } catch { }
        }
        try { Directory.Delete(tempFolder, true); } catch { }
    }
}