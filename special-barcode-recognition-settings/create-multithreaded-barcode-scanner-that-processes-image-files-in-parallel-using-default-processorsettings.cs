// Title: Multithreaded barcode scanning of generated images
// Description: Demonstrates generating several barcode types, storing them in a temporary folder, and scanning them concurrently using Aspose.BarCode's default ProcessorSettings.
// Category-Description: This example belongs to the Aspose.BarCode image processing collection, illustrating how to use BarcodeGenerator for encoding and BarCodeReader for decoding in a parallel workflow. Typical use cases include batch processing of scanned documents, high‑throughput inventory systems, and automated quality checks where developers need to read multiple barcodes efficiently.
// Prompt: Create a multithreaded barcode scanner that processes image files in parallel using default ProcessorSettings.
// Tags: barcode, scanning, parallel, multithreading, aspose.barcode, generation, recognition, image

using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Diagnostics;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program demonstrating parallel barcode scanning using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Generates sample barcode images, then reads them concurrently with default ProcessorSettings.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for generated barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define a list of barcode types, their data, and target file names
        var samples = new List<(BaseEncodeType type, string text, string fileName)>
        {
            (EncodeTypes.Code128, "CODE128-12345", "code128.png"),
            (EncodeTypes.QR, "https://example.com", "qr.png"),
            (EncodeTypes.Pdf417, "PDF417 Sample Text", "pdf417.png"),
            (EncodeTypes.DataMatrix, "DM1234567890", "datamatrix.png"),
            (EncodeTypes.Aztec, "AztecSample", "aztec.png")
        };

        var generatedFiles = new List<string>();

        // Generate barcode images and collect their file paths
        foreach (var (type, text, fileName) in samples)
        {
            string filePath = Path.Combine(tempFolder, fileName);
            using (var generator = new BarcodeGenerator(type, text))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            generatedFiles.Add(filePath);
        }

        Console.WriteLine($"Generated {generatedFiles.Count} barcode images in '{tempFolder}'.");

        // Start timing the parallel barcode reading operation
        var stopwatch = Stopwatch.StartNew();

        // Process each image file in parallel using the default ProcessorSettings
        Parallel.ForEach(generatedFiles, filePath =>
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                return;
            }

            try
            {
                // Initialize the reader for all supported barcode types
                using (var reader = new BarCodeReader(filePath, DecodeType.AllSupportedTypes))
                {
                    BarCodeResult[] results = reader.ReadBarCodes();

                    // Output results or indicate that no barcode was detected
                    if (results.Length == 0)
                    {
                        Console.WriteLine($"{Path.GetFileName(filePath)}: No barcode detected.");
                    }
                    else
                    {
                        foreach (var result in results)
                        {
                            Console.WriteLine($"{Path.GetFileName(filePath)}: {result.CodeTypeName} - {result.CodeText}");
                        }
                    }
                }
            }
            catch (ArgumentException ex) when (ex.Message.Contains("Image loading failed"))
            {
                // Handle cases where the image cannot be loaded (e.g., corrupted file)
                Console.WriteLine($"{Path.GetFileName(filePath)}: Skipped (unloadable image).");
            }
            catch (Exception ex)
            {
                // Log any unexpected errors during processing
                Console.WriteLine($"{Path.GetFileName(filePath)}: Error - {ex.Message}");
            }
        });

        // Stop timing and report elapsed time
        stopwatch.Stop();
        Console.WriteLine($"Parallel processing completed in {stopwatch.ElapsedMilliseconds} ms.");

        // Attempt to clean up the temporary folder; ignore any errors
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Cleanup errors are intentionally ignored
        }
    }
}