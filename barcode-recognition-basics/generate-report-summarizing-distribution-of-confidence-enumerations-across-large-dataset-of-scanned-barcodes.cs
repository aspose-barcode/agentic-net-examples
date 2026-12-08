// Title: Barcode Confidence Distribution Report
// Description: Generates sample barcodes, reads them back, and reports the count of each confidence level returned by the Aspose.BarCode recognizer.
// Category-Description: This example demonstrates combined barcode generation and recognition using Aspose.BarCode. It showcases the BarcodeGenerator for creating images, BarCodeReader for decoding, and BarCodeResult.Confidence for evaluating scan quality. Typical use cases include batch processing of barcodes, quality assessment, and reporting confidence metrics across large datasets. Developers often need to generate test data, read multiple formats, and summarize recognition confidence for analytics or debugging.
// Prompt: Generate a report summarizing the distribution of Confidence enumerations across a large dataset of scanned barcodes.
// Tags: barcode symbology, generation, recognition, confidence, report, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates how to generate a set of barcodes, read them, and produce a confidence distribution report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates barcodes, reads them, tallies confidence levels, and outputs a report.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for generated barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define sample barcode specifications (symbology type and associated text)
        var samples = new List<(BaseEncodeType encodeType, string codeText)>
        {
            (EncodeTypes.Code128, "Sample001"),
            (EncodeTypes.QR, "Sample002"),
            (EncodeTypes.DataMatrix, "Sample003"),
            (EncodeTypes.Aztec, "Sample004"),
            (EncodeTypes.Pdf417, "Sample005")
        };

        // Store file paths of generated barcode images
        var generatedFiles = new List<string>();

        // -----------------------------------------------------------------
        // Generate barcode images using BarcodeGenerator and save as PNG
        // -----------------------------------------------------------------
        foreach (var (encodeType, codeText) in samples)
        {
            string filePath = Path.Combine(tempFolder, $"{encodeType}_{codeText}.png");
            using (var generator = new BarcodeGenerator(encodeType, codeText))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            generatedFiles.Add(filePath);
        }

        // Initialize a tally dictionary for each possible confidence enumeration
        var confidenceTally = new Dictionary<BarCodeConfidence, int>
        {
            { BarCodeConfidence.None, 0 },
            { BarCodeConfidence.Moderate, 0 },
            { BarCodeConfidence.Strong, 0 }
        };

        // ---------------------------------------------------------------
        // Read each generated barcode, extract confidence, and update tally
        // ---------------------------------------------------------------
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
                    BarCodeResult[] results = reader.ReadBarCodes();
                    foreach (BarCodeResult result in results)
                    {
                        BarCodeConfidence confidence = result.Confidence;
                        if (confidenceTally.ContainsKey(confidence))
                        {
                            confidenceTally[confidence]++;
                        }
                        else
                        {
                            confidenceTally[confidence] = 1;
                        }
                    }
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Failed to read {file}: {ex.Message}");
            }
        }

        // ------------------------------
        // Output the confidence distribution report
        // ------------------------------
        Console.WriteLine("Confidence Distribution Report:");
        foreach (var kvp in confidenceTally)
        {
            Console.WriteLine($"{kvp.Key}: {kvp.Value}");
        }

        // Optional cleanup of temporary files and folder
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Suppress any errors during cleanup
        }
    }
}