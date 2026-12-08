// Title: Read barcodes from an image with high‑quality settings and export results to a text file
// Description: Demonstrates loading a barcode image, configuring the reader for high‑quality processing, allowing incorrect barcodes, extracting decoded text and confidence values, and saving them to a TXT file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to use BarCodeReader with QualitySettings to improve detection accuracy and handle imperfect barcodes. Typical use cases include batch scanning of images, processing low‑resolution or damaged barcodes, and exporting results for downstream systems. Developers often need to adjust quality, enable AllowIncorrectBarcodes, and retrieve confidence scores for validation.
// Prompt: Load a barcode image, apply QualitySettings.HighQuality, enable AllowIncorrectBarcodes, read barcodes, and create TXT list of decoded texts with confidence.
// Tags: barcode recognition, high quality, allow incorrect barcodes, confidence, txt output, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading barcodes from an image using Aspose.BarCode with high‑quality settings,
/// allowing incorrect barcodes, and exporting decoded text and confidence values to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Loads the image, configures the reader, extracts barcode data,
    /// and writes the results to a TXT file.
    /// </summary>
    static void Main()
    {
        // Path to the barcode image (adjust as needed)
        string imagePath = "barcode.png";

        // Verify that the image file exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Define the output text file path and prepare a collection for result lines
        string outputPath = "decoded_results.txt";
        var outputLines = new List<string>();

        // Initialize the barcode reader for all supported symbologies
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Apply high‑quality settings and allow detection of imperfect barcodes
            reader.QualitySettings = QualitySettings.HighQuality;
            reader.QualitySettings.AllowIncorrectBarcodes = true;

            // Read all barcodes present in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Process each detected barcode
            foreach (BarCodeResult result in results)
            {
                // Build a line containing the decoded text and its confidence score
                string line = $"Text: {result.CodeText}, Confidence: {result.Confidence}";
                Console.WriteLine(line);
                outputLines.Add(line);
            }
        }

        // Write all collected result lines to the specified text file
        File.WriteAllLines(outputPath, outputLines);
        Console.WriteLine($"Decoded results written to: {outputPath}");
    }
}