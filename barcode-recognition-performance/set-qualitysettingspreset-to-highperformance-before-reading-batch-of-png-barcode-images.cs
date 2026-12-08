// Title: Batch read PNG barcodes with high-performance quality settings
// Description: Generates a set of Code128 barcode PNG images, then reads them using Aspose.BarCode with the QualitySettings preset set to HighPerformance for faster processing.
// Category-Description: This example belongs to the Aspose.BarCode image recognition category, illustrating how to configure QualitySettings for optimal performance when processing multiple barcode images. It showcases the BarCodeReader, BarcodeGenerator, and QualitySettings classes, common in scenarios such as bulk scanning, inventory automation, and high-throughput barcode decoding.
// Prompt: Set QualitySettings.Preset to HighPerformance before reading a batch of PNG barcode images.
// Tags: barcode, code128, png, reading, qualitysettings, highperformance, aspose.barcode, batch-processing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a batch of PNG barcode images and reading them
/// with the HighPerformance quality preset using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary barcode images,
    /// reads them with high‑performance settings, and cleans up resources.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the batch
        string batchFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // Generate sample PNG barcode images
        var generatedFiles = new System.Collections.Generic.List<string>();
        for (int i = 1; i <= 5; i++)
        {
            string filePath = Path.Combine(batchFolder, $"barcode_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, $"Sample{i}"))
            {
                // Save each barcode as a PNG file
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            generatedFiles.Add(filePath);
        }

        // Read each barcode image with HighPerformance quality preset
        foreach (string file in generatedFiles)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                continue;
            }

            try
            {
                using (var reader = new BarCodeReader(file, DecodeType.AllSupportedTypes))
                {
                    // Apply the high‑performance quality setting before decoding
                    reader.QualitySettings = QualitySettings.HighPerformance;

                    BarCodeResult[] results = reader.ReadBarCodes();
                    if (results.Length == 0)
                    {
                        Console.WriteLine($"No barcodes detected in {Path.GetFileName(file)}");
                    }
                    else
                    {
                        foreach (BarCodeResult result in results)
                        {
                            Console.WriteLine($"{Path.GetFileName(file)}: {result.CodeTypeName} - {result.CodeText}");
                        }
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Failed to read {Path.GetFileName(file)}: {ex.Message}");
            }
        }

        // Cleanup: delete temporary files and folder
        foreach (string file in generatedFiles)
        {
            try { File.Delete(file); } catch { }
        }
        try { Directory.Delete(batchFolder, true); } catch { }
    }
}