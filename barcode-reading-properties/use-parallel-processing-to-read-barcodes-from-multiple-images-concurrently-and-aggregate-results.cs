// Title: Parallel Barcode Reading from Multiple Images
// Description: Demonstrates generating sample barcode images, then reading them concurrently using Parallel.ForEach and aggregating the results.
// Category-Description: This example belongs to the batch processing category of Aspose.BarCode operations. It showcases the use of BarcodeGenerator for image creation and BarCodeReader for recognition, combined with .NET parallelism to efficiently handle multiple files. Typical scenarios include high‑throughput scanning, automated inventory checks, and bulk data extraction where developers need to process many barcode images quickly.
// Prompt: Use parallel processing to read barcodes from multiple images concurrently and aggregate results.
// Tags: barcode symbology, parallel processing, batch reading, aspose.barcode, code128, image generation, result aggregation

using System;
using System.IO;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates parallel processing of barcode images using Aspose.BarCode.
/// Generates sample images, reads them concurrently, and aggregates the results.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, reads them in parallel, and prints aggregated results.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Create a unique temporary folder for sample barcode images
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // --------------------------------------------------------------------
        // Generate sample barcode images (Code128) and collect their file paths
        // --------------------------------------------------------------------
        List<string> imageFiles = new List<string>();
        for (int i = 1; i <= 5; i++)
        {
            string codeText = $"CODE{i:D3}";
            string filePath = Path.Combine(tempFolder, $"barcode_{i}.png");
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
                generator.Parameters.BackColor = Aspose.Drawing.Color.White;
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            imageFiles.Add(filePath);
        }

        // --------------------------------------------------------------------
        // Thread‑safe collection to aggregate barcode read results from all threads
        // --------------------------------------------------------------------
        ConcurrentBag<string> aggregatedResults = new ConcurrentBag<string>();

        // --------------------------------------------------------------------
        // Parallel processing of barcode reading using Parallel.ForEach
        // --------------------------------------------------------------------
        Parallel.ForEach(imageFiles, file =>
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                return;
            }

            try
            {
                using (BarCodeReader reader = new BarCodeReader(file, DecodeType.AllSupportedTypes))
                {
                    // Perform the read operation
                    reader.ReadBarCodes();

                    // Add each found barcode to the concurrent collection
                    foreach (BarCodeResult result in reader.FoundBarCodes)
                    {
                        string entry = $"File:{Path.GetFileName(file)} Type:{result.CodeTypeName} Text:{result.CodeText}";
                        aggregatedResults.Add(entry);
                    }
                }
            }
            catch (ArgumentException)
            {
                Console.WriteLine($"Unable to load image: {file}");
            }
        });

        // --------------------------------------------------------------------
        // Output aggregated results to the console
        // --------------------------------------------------------------------
        Console.WriteLine("Aggregated Barcode Read Results:");
        foreach (string line in aggregatedResults)
        {
            Console.WriteLine(line);
        }

        // --------------------------------------------------------------------
        // Clean up temporary files and folder
        // --------------------------------------------------------------------
        foreach (string file in imageFiles)
        {
            try { File.Delete(file); } catch { }
        }
        try { Directory.Delete(tempFolder, true); } catch { }
    }
}