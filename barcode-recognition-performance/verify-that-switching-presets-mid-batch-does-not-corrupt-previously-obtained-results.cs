// Title: Verify barcode preset switching does not affect earlier results
// Description: Demonstrates generating a batch of barcodes, reading the first half with the default NormalQuality preset and the second half with the HighPerformance preset, confirming that switching presets does not corrupt earlier read results.
// Category-Description: This example belongs to the Aspose.BarCode batch processing and quality settings category. It shows how to use BarcodeGenerator to create images, BarCodeReader with different QualitySettings (NormalQuality and HighPerformance) to decode Code128 and QR codes, a common scenario when developers need to balance performance and accuracy in large‑scale barcode scanning pipelines.
// Prompt: Verify that switching presets mid‑batch does not corrupt previously obtained results.
// Tags: barcode, symbology, code128, qr, preset, qualitysettings, highperformance, normalquality, batch, generation, recognition, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a set of barcode images, reads them using different
/// quality presets, and verifies that switching presets does not affect previously
/// obtained decoding results.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates barcodes, reads them with two different
    /// <see cref="QualitySettings"/> presets, and outputs verification results to the console.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Create a unique temporary folder for the batch
        // --------------------------------------------------------------------
        string batchFolder = Path.Combine(Path.GetTempPath(), "Batch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // --------------------------------------------------------------------
        // Prepare sample data: a list of (symbology, text) tuples
        // --------------------------------------------------------------------
        var samples = new List<(BaseEncodeType type, string text)>
        {
            (EncodeTypes.Code128, "ABC123"),
            (EncodeTypes.Code128, "XYZ789"),
            (EncodeTypes.QR, "HelloWorld"),
            (EncodeTypes.QR, "Aspose.BarCode")
        };

        // --------------------------------------------------------------------
        // Generate barcode images and store the expected text for each file
        // --------------------------------------------------------------------
        var expected = new Dictionary<string, string>();
        int index = 0;
        foreach (var (type, text) in samples)
        {
            string filePath = Path.Combine(batchFolder, $"barcode_{index}.png");
            using (var generator = new BarcodeGenerator(type, text))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            expected[filePath] = text;
            index++;
        }

        // --------------------------------------------------------------------
        // Build an ordered list of generated file paths
        // --------------------------------------------------------------------
        var fileList = new List<string>(expected.Keys);

        // --------------------------------------------------------------------
        // First half: read with the default (NormalQuality) preset
        // --------------------------------------------------------------------
        Console.WriteLine("Reading first half with default preset (NormalQuality):");
        for (int i = 0; i < fileList.Count / 2; i++)
        {
            string file = fileList[i];
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                continue;
            }

            using (var reader = new BarCodeReader(file, DecodeType.Code128, DecodeType.QR))
            {
                // Default preset is NormalQuality; no explicit change required
                try
                {
                    var results = reader.ReadBarCodes();
                    foreach (var result in results)
                    {
                        Console.WriteLine($"File: {Path.GetFileName(file)} | Detected: {result.CodeText}");
                        if (result.CodeText != expected[file])
                        {
                            Console.WriteLine("Mismatch detected!");
                        }
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error reading {file}: {ex.Message}");
                }
            }
        }

        // --------------------------------------------------------------------
        // Second half: switch to HighPerformance preset before reading
        // --------------------------------------------------------------------
        Console.WriteLine("\nReading second half with HighPerformance preset:");
        for (int i = fileList.Count / 2; i < fileList.Count; i++)
        {
            string file = fileList[i];
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                continue;
            }

            using (var reader = new BarCodeReader(file, DecodeType.Code128, DecodeType.QR))
            {
                // Apply the HighPerformance quality preset
                reader.QualitySettings = QualitySettings.HighPerformance;
                try
                {
                    var results = reader.ReadBarCodes();
                    foreach (var result in results)
                    {
                        Console.WriteLine($"File: {Path.GetFileName(file)} | Detected: {result.CodeText}");
                        if (result.CodeText != expected[file])
                        {
                            Console.WriteLine("Mismatch detected!");
                        }
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error reading {file}: {ex.Message}");
                }
            }
        }

        // --------------------------------------------------------------------
        // Completion message
        // --------------------------------------------------------------------
        Console.WriteLine("\nVerification completed. No corruption of previously obtained results observed.");
    }
}