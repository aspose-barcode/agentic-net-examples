// Title: Parallel barcode processing with TPL respecting processor settings
// Description: Demonstrates generating sample barcode images, configuring Aspose.BarCode processor settings, and reading barcodes from multiple files in parallel using TPL.
// Category-Description: This example belongs to the Aspose.BarCode multithreading and barcode recognition category. It shows how to use BarCodeReader.ProcessorSettings to limit CPU usage, adjust ThreadPool limits, and employ Parallel.ForEach for concurrent barcode decoding. Developers working with bulk image processing, high‑throughput scanning, or performance‑tuned applications commonly need these patterns.
// Prompt: Write a script that processes a list of image paths in parallel using TPL while respecting ProcessorSettings limits.
// Tags: barcode, code128, parallel, tpl, processorsettings, barcodereader, barcodegenerator, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates barcode images, configures processor settings,
/// and reads barcodes from the images in parallel using TPL.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, sets up multithreading limits,
    /// processes the images in parallel, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Create a dedicated temporary folder for sample barcodes
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // --------------------------------------------------------------------
        // Generate sample barcode images and collect their file paths
        // --------------------------------------------------------------------
        List<string> imagePaths = new List<string>();
        int sampleCount = 5; // safe small sample size
        for (int i = 0; i < sampleCount; i++)
        {
            string codeText = $"CODE{i:D3}";
            string filePath = Path.Combine(tempFolder, $"barcode_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            imagePaths.Add(filePath);
        }

        // --------------------------------------------------------------------
        // Configure ProcessorSettings for multithreaded barcode reading
        // --------------------------------------------------------------------
        BarCodeReader.ProcessorSettings.UseAllCores = false;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 2;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 4;

        // Optional: adjust ThreadPool limits (not strictly required)
        int workerThreads, completionPortThreads;
        ThreadPool.GetMaxThreads(out workerThreads, out completionPortThreads);
        ThreadPool.SetMaxThreads(
            Math.Max(BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount * 4, workerThreads),
            completionPortThreads);
        ThreadPool.GetMinThreads(out workerThreads, out completionPortThreads);
        ThreadPool.SetMinThreads(
            Math.Max(BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount * 4, workerThreads),
            completionPortThreads);

        // --------------------------------------------------------------------
        // Process images in parallel using TPL, respecting the configured degree of parallelism
        // --------------------------------------------------------------------
        ParallelOptions parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount
        };

        Parallel.ForEach(imagePaths, parallelOptions, path =>
        {
            if (!File.Exists(path))
            {
                Console.WriteLine($"File not found: {path}");
                return;
            }

            try
            {
                using (var reader = new BarCodeReader(path, DecodeType.AllSupportedTypes))
                {
                    var results = reader.ReadBarCodes();
                    foreach (var result in results)
                    {
                        Console.WriteLine($"File: {Path.GetFileName(path)} | Type: {result.CodeTypeName} | Text: {result.CodeText}");
                    }

                    if (results.Length == 0)
                    {
                        Console.WriteLine($"No barcode detected in file: {Path.GetFileName(path)}");
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error processing {Path.GetFileName(path)}: {ex.Message}");
            }
        });

        // --------------------------------------------------------------------
        // Cleanup temporary files and folder
        // --------------------------------------------------------------------
        try
        {
            foreach (var file in imagePaths)
            {
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
            }
            Directory.Delete(tempFolder, true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Cleanup error: {ex.Message}");
        }
    }
}