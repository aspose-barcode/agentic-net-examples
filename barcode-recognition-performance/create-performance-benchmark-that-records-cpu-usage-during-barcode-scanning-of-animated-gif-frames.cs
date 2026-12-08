// Title: Barcode scanning performance benchmark for animated GIF frames
// Description: Demonstrates how to benchmark CPU usage while scanning barcode images that represent frames of an animated GIF using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode performance testing category. It showcases the use of BarcodeGenerator to create sample QR code images, BarCodeReader for barcode recognition, and .NET Process metrics to measure CPU consumption. Developers working on high‑throughput scanning or real‑time image processing often need to evaluate CPU load and optimize multithreading settings; this snippet provides a reusable pattern for such scenarios.
// Prompt: Create a performance benchmark that records CPU usage during barcode scanning of animated GIF frames.
// Tags: barcode symbology, performance benchmark, cpu usage, gif frames, aspose.barcode, barcode recognition, barcode generation

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Provides a console application that generates sample barcode images,
/// treats them as frames of an animated GIF, and measures CPU time spent
/// scanning each frame using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the benchmark application.
    /// Generates QR code frames, configures multithreaded scanning,
    /// and reports CPU usage per frame.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for generated barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeGifBenchmark_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Number of frames to simulate in the animated GIF
        int frameCount = 5;
        List<string> imagePaths = new List<string>();

        // Generate sample barcode images (QR codes) to simulate GIF frames
        for (int i = 0; i < frameCount; i++)
        {
            string codeText = "Test" + i;
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
            {
                string imagePath = Path.Combine(tempFolder, $"frame{i}.png");
                generator.Save(imagePath, BarCodeImageFormat.Png);
                imagePaths.Add(imagePath);
            }
        }

        // Configure multithreaded processing (optional)
        BarCodeReader.ProcessorSettings.UseAllCores = true;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = Environment.ProcessorCount;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = Environment.ProcessorCount * 2;

        // Prepare for CPU usage measurement
        BaseDecodeType decodeType = DecodeType.AllSupportedTypes;
        Process currentProcess = Process.GetCurrentProcess();

        // Benchmark CPU usage for scanning each frame
        for (int i = 0; i < imagePaths.Count; i++)
        {
            string path = imagePaths[i];

            // Record CPU time before processing the frame
            TimeSpan cpuBefore = currentProcess.TotalProcessorTime;

            using (BarCodeReader reader = new BarCodeReader(path, decodeType))
            {
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Output detection result to ensure the barcode is actually processed
                    Console.WriteLine($"Frame {i}: Detected {result.CodeTypeName} - {result.CodeText}");
                }
            }

            // Record CPU time after processing the frame
            TimeSpan cpuAfter = currentProcess.TotalProcessorTime;
            TimeSpan cpuUsed = cpuAfter - cpuBefore;

            // Report CPU time consumed for this frame
            Console.WriteLine($"Frame {i}: CPU time used {cpuUsed.TotalMilliseconds} ms");
        }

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
}