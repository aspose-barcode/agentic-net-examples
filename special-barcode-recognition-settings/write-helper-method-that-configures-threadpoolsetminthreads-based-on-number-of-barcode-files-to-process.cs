// Title: ThreadPool Configuration for Barcode Processing Example
// Description: Demonstrates generating barcode images, configuring the thread pool based on the number of files, and reading the barcodes back.
// Category-Description: Shows a typical Aspose.BarCode workflow: creating barcodes with BarcodeGenerator, reading them with BarCodeReader, and adjusting ThreadPool settings for parallel processing. This example belongs to the barcode generation and recognition category, illustrating how developers can tune thread pool minima to match workload size for improved performance.
// Prompt: Write a helper method that configures ThreadPool.SetMinThreads based on the number of barcode files to process.
// Tags: barcode generation, barcode recognition, threadpool, code128, png, aspose.barcode

using System;
using System.IO;
using System.Threading;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that creates barcode images, configures the thread pool,
/// reads the barcodes back, and cleans up temporary files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates sample barcodes, sets up the thread pool,
    /// reads the barcodes, and performs cleanup.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate a few sample barcode images and collect their file paths
        List<string> barcodeFiles = new List<string>();
        for (int i = 1; i <= 5; i++)
        {
            string filePath = Path.Combine(tempFolder, $"barcode_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, $"CODE{i}"))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles.Add(filePath);
        }

        // Adjust the ThreadPool minimum worker threads based on the number of barcode files
        ConfigureThreadPoolForBarcodes(barcodeFiles.Count);

        // Read back the generated barcodes (demonstration of recognition)
        foreach (string file in barcodeFiles)
        {
            if (File.Exists(file))
            {
                using (var reader = new BarCodeReader(file, DecodeType.Code128))
                {
                    reader.ReadBarCodes();
                    foreach (BarCodeResult result in reader.FoundBarCodes)
                    {
                        Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                    }
                }
            }
        }

        // Clean up temporary files
        foreach (string file in barcodeFiles)
        {
            try { File.Delete(file); } catch { }
        }

        // Remove the temporary folder
        try { Directory.Delete(tempFolder, true); } catch { }
    }

    /// <summary>
    /// Configures the ThreadPool's minimum number of worker threads based on the supplied file count.
    /// </summary>
    /// <param name="fileCount">The number of barcode files to be processed.</param>
    static void ConfigureThreadPoolForBarcodes(int fileCount)
    {
        if (fileCount < 0)
            throw new ArgumentOutOfRangeException(nameof(fileCount), "File count cannot be negative.");

        // Retrieve current minimum thread settings
        ThreadPool.GetMinThreads(out int workerThreads, out int completionPortThreads);

        // Ensure at least one worker thread and set the new minimum based on file count
        int newMin = Math.Max(fileCount, 1);
        bool success = ThreadPool.SetMinThreads(newMin, completionPortThreads);

        // Log the result of the ThreadPool configuration
        Console.WriteLine($"ThreadPool.SetMinThreads called with workerThreads={newMin}, success={success}");
    }
}