// Title: Parallel barcode reading using multiple CPU cores
// Description: Demonstrates generating several Code128 barcode images, then reading them concurrently across all processor cores.
// Category-Description: This example belongs to the Aspose.BarCode multi‑threaded processing category. It shows how to configure BarCodeReader's ProcessorSettings for parallel execution, use Parallel.ForEach, and work with BarcodeGenerator and BarCodeReader classes—common tasks when handling bulk barcode recognition in high‑throughput applications.
// Prompt: Parallelize barcode reading across multiple CPU cores by creating separate BarCodeReader instances for each image.
// Tags: code128, barcode generation, barcode recognition, parallel processing, multithreading, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates barcode images and reads them in parallel using all available CPU cores.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates sample Code128 barcodes, configures multithreaded recognition, processes the images in parallel,
    /// and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for sample barcodes
        string tempFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Sample data for barcode generation
        var samples = new List<string> { "12345", "ABCDE", "987654321", "HelloWorld", "Test123" };
        var imageFiles = new List<string>();

        // Generate barcode images and collect their file paths
        foreach (string text in samples)
        {
            string filePath = Path.Combine(tempFolder, $"{text}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, text))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            imageFiles.Add(filePath);
        }

        // Enable multithreaded recognition using all available cores
        BarCodeReader.ProcessorSettings.UseAllCores = true;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = Environment.ProcessorCount * 2;

        // Set up parallel options to limit degree of parallelism to the number of processors
        var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount };

        // Parallel reading of barcodes
        Parallel.ForEach(imageFiles, parallelOptions, file =>
        {
            try
            {
                // Each thread creates its own BarCodeReader instance for the current image
                using (var reader = new BarCodeReader(file, DecodeType.AllSupportedTypes))
                {
                    BarCodeResult[] results = reader.ReadBarCodes();
                    foreach (var result in results)
                    {
                        Console.WriteLine($"{Path.GetFileName(file)} => {result.CodeTypeName}: {result.CodeText}");
                    }
                }
            }
            catch (ArgumentException ex) when (ex.Message.Contains("Image loading failed"))
            {
                // Handle cases where the image cannot be loaded (e.g., corrupted file)
                Console.WriteLine($"Skipping unreadable file '{Path.GetFileName(file)}': {ex.Message}");
            }
            catch (Exception ex)
            {
                // Log any other unexpected errors during processing
                Console.WriteLine($"Error processing '{Path.GetFileName(file)}': {ex.Message}");
            }
        });

        // Clean up temporary files and directory
        try
        {
            foreach (var file in imageFiles)
            {
                File.Delete(file);
            }
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program exit
        }
    }
}