// Title: Multi‑Threaded vs Single‑Threaded Barcode Recognition Throughput Comparison
// Description: Demonstrates how to enable multi‑threaded barcode recognition using Aspose.BarCode and measures the processing time compared to single‑threaded execution on a set of generated barcode images.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, illustrating the use of BarCodeReader with ProcessorSettings to control threading behavior. Developers often need to optimize barcode scanning performance for large batches of images, adjusting core usage and thread pool settings to achieve higher throughput. The sample shows typical patterns for configuring multi‑core processing, measuring elapsed time, and cleaning up resources.
/// Prompt: Enable multi‑threaded recognition and compare throughput against single‑threaded execution on a set of images.
/// Tags: barcode, recognition, multithreading, performance, aspose.barcode, code128, image processing

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates barcode generation, single‑threaded and multi‑threaded recognition,
/// and compares their processing throughput.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the sample. Generates barcodes, runs recognition in both modes,
    /// outputs timing results, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for sample barcodes
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate sample barcode images
        List<string> barcodeFiles = GenerateSampleBarcodes(tempFolder, 5);

        // Perform single‑threaded recognition and display results
        var singleResult = RecognizeBarcodes(barcodeFiles, useMultithread: false);
        Console.WriteLine($"Single‑threaded: total barcodes found = {singleResult.totalFound}, time = {singleResult.elapsedMs} ms");

        // Perform multi‑threaded recognition and display results
        var multiResult = RecognizeBarcodes(barcodeFiles, useMultithread: true);
        Console.WriteLine($"Multi‑threaded: total barcodes found = {multiResult.totalFound}, time = {multiResult.elapsedMs} ms");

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
    /// Generates a specified number of Code128 barcode images and saves them as PNG files.
    /// </summary>
    /// <param name="folder">The folder where barcode images will be saved.</param>
    /// <param name="count">Number of barcode images to generate.</param>
    /// <returns>List of file paths for the generated barcode images.</returns>
    static List<string> GenerateSampleBarcodes(string folder, int count)
    {
        var files = new List<string>();
        for (int i = 0; i < count; i++)
        {
            string filePath = Path.Combine(folder, $"barcode_{i}.png");
            string codeText = $"Sample{i}";
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            files.Add(filePath);
        }
        return files;
    }

    /// <summary>
    /// Recognizes barcodes in the provided files using either single‑threaded or multi‑threaded settings.
    /// </summary>
    /// <param name="files">List of image file paths to process.</param>
    /// <param name="useMultithread">If true, enables multi‑core processing; otherwise, forces single‑core execution.</param>
    /// <returns>Tuple containing total barcodes found and elapsed time in milliseconds.</returns>
    static (int totalFound, long elapsedMs) RecognizeBarcodes(List<string> files, bool useMultithread)
    {
        // Configure processor settings based on threading mode
        if (useMultithread)
        {
            BarCodeReader.ProcessorSettings.UseAllCores = true;
            BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = Environment.ProcessorCount * 2;
        }
        else
        {
            BarCodeReader.ProcessorSettings.UseAllCores = false;
            BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 1;
            BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 0;
        }

        // Optionally adjust ThreadPool limits for the multi‑threaded scenario
        if (useMultithread)
        {
            int workerThreads, completionPortThreads;
            ThreadPool.GetMaxThreads(out workerThreads, out completionPortThreads);
            ThreadPool.SetMaxThreads(Math.Max(Environment.ProcessorCount * 4, workerThreads), completionPortThreads);
            ThreadPool.GetMinThreads(out workerThreads, out completionPortThreads);
            ThreadPool.SetMinThreads(Math.Max(Environment.ProcessorCount * 4, workerThreads), completionPortThreads);
        }

        int totalFound = 0;
        Stopwatch watch = Stopwatch.StartNew();

        // Iterate through each file and read barcodes
        foreach (string file in files)
        {
            if (!File.Exists(file))
                continue;

            using (var reader = new BarCodeReader(file, DecodeType.AllSupportedTypes))
            {
                reader.ReadBarCodes();
                totalFound += reader.FoundCount;
            }
        }

        watch.Stop();
        return (totalFound, watch.ElapsedMilliseconds);
    }
}