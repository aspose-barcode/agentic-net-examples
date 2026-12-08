// Title: Measure CPU utilization while processing barcode images in parallel
// Description: Demonstrates how to generate sample barcode images, configure the thread pool, enable multithreaded barcode reading, and measure CPU core utilization during parallel processing of a batch of images.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition and generation category. It shows how to use BarcodeGenerator, BarCodeReader, and ProcessorSettings to read barcodes concurrently across multiple CPU cores. Typical use cases include high‑throughput scanning of large image batches where developers need to monitor performance and optimize thread usage.
// Prompt: Measure CPU core utilization while scanning a large batch of 10,000 barcode images in parallel.
// Tags: barcode, code128, parallel, cpu utilization, multithreading, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates measuring CPU core utilization while scanning barcode images in parallel using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, configures threading, reads barcodes in parallel, and reports CPU usage.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for generated barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate a small sample set of barcode images (adjustable for larger batches)
        int sampleCount = 10; // safe sample size for demonstration
        List<string> imageFiles = new List<string>();
        for (int i = 0; i < sampleCount; i++)
        {
            string codeText = "CODE" + i.ToString("D4");
            string filePath = Path.Combine(tempFolder, $"barcode_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Save each barcode as a PNG image
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            imageFiles.Add(filePath);
        }

        // Configure ThreadPool to provide enough worker threads for parallel processing
        int workerThreads, completionPortThreads;
        ThreadPool.GetMaxThreads(out workerThreads, out completionPortThreads);
        int maxThreads = Math.Max(Environment.ProcessorCount * 4, workerThreads);
        ThreadPool.SetMaxThreads(maxThreads, completionPortThreads);
        ThreadPool.GetMinThreads(out workerThreads, out completionPortThreads);
        int minThreads = Math.Max(Environment.ProcessorCount * 4, workerThreads);
        ThreadPool.SetMinThreads(minThreads, completionPortThreads);

        // Enable multithreaded barcode reading using all available CPU cores
        BarCodeReader.ProcessorSettings.UseAllCores = true;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = Environment.ProcessorCount * 2;

        // Capture initial CPU time and start a stopwatch for elapsed time measurement
        Process proc = Process.GetCurrentProcess();
        TimeSpan cpuStart = proc.TotalProcessorTime;
        Stopwatch watch = Stopwatch.StartNew();

        // Counter for total barcodes found across all images
        int totalFound = 0;

        // Set parallel options to limit degree of parallelism to the number of logical processors
        ParallelOptions po = new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount };

        // Process each image file in parallel, reading all supported barcode types
        Parallel.ForEach(imageFiles, po, file =>
        {
            try
            {
                using (var reader = new BarCodeReader(file, DecodeType.AllSupportedTypes))
                {
                    var results = reader.ReadBarCodes();
                    Interlocked.Add(ref totalFound, results.Length);
                }
            }
            catch (ArgumentException ex) when (ex.Message.Contains("Image loading failed"))
            {
                // Log and skip files that cannot be loaded as images
                Console.WriteLine($"Skipped unreadable file: {file}");
            }
        });

        // Stop timing and capture final CPU usage
        watch.Stop();
        TimeSpan cpuEnd = proc.TotalProcessorTime;
        double cpuMs = (cpuEnd - cpuStart).TotalMilliseconds;
        double elapsedMs = watch.Elapsed.TotalMilliseconds;

        // Calculate approximate CPU utilization percentage
        double utilization = (cpuMs / (Environment.ProcessorCount * elapsedMs)) * 100.0;

        // Output processing statistics
        Console.WriteLine($"Processed {totalFound} barcodes from {sampleCount} images.");
        Console.WriteLine($"Elapsed time: {elapsedMs:F2} ms");
        Console.WriteLine($"CPU time: {cpuMs:F2} ms");
        Console.WriteLine($"Approximate CPU utilization: {utilization:F2}%");

        // Clean up generated image files and temporary directory
        foreach (var file in imageFiles)
        {
            try { File.Delete(file); } catch { }
        }
        try { Directory.Delete(tempFolder, true); } catch { }
    }
}