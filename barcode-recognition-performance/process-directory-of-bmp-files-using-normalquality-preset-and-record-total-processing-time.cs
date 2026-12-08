// Title: Process BMP barcode files with NormalQuality preset and measure total time
// Description: Demonstrates generating BMP barcode images, reading them using Aspose.BarCode with the NormalQuality preset, and recording the overall processing duration.
// Category-Description: This example belongs to the Aspose.BarCode image processing and recognition category. It shows how to generate barcode images, configure quality settings, and use BarCodeReader to decode multiple symbologies. Developers working with batch barcode scanning, performance measurement, or image quality presets will find this pattern useful for automating bulk operations.
// Prompt: Process a directory of BMP files using NormalQuality preset and record total processing time.
// Tags: barcode generation, barcode recognition, bmp, normalquality, performance, aspose.barcode, batch processing

using System;
using System.IO;
using System.Diagnostics;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates batch generation of BMP barcode images, reading them with a NormalQuality preset,
/// and measuring the total processing time using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates sample barcodes, processes them, and reports performance.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Create a unique temporary folder for generated BMP files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BmpBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define sample barcode data (type and text) to be generated
        var samples = new List<(BaseEncodeType encodeType, string text)>
        {
            (EncodeTypes.Code128, "Sample123"),
            (EncodeTypes.QR, "https://example.com"),
            (EncodeTypes.DataMatrix, "DM12345"),
            (EncodeTypes.Aztec, "AztecCode"),
            (EncodeTypes.Pdf417, "PDF417Sample")
        };

        var generatedFiles = new List<string>();

        // Generate BMP barcode images and store their file paths
        for (int i = 0; i < samples.Count; i++)
        {
            var (encodeType, text) = samples[i];
            string filePath = Path.Combine(tempFolder, $"barcode_{i}.bmp");
            using (var generator = new BarcodeGenerator(encodeType, text))
            {
                generator.Save(filePath, BarCodeImageFormat.Bmp);
            }
            generatedFiles.Add(filePath);
        }

        // Start timing the batch reading operation
        var stopwatch = new Stopwatch();
        stopwatch.Start();

        // Process each generated BMP file with NormalQuality preset
        foreach (string file in generatedFiles)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"File not found: {file}");
                continue;
            }

            using (var reader = new BarCodeReader(file, DecodeType.AllSupportedTypes))
            {
                // Apply the NormalQuality preset for balanced speed and accuracy
                reader.QualitySettings = QualitySettings.NormalQuality;

                BarCodeResult[] results;
                try
                {
                    // Attempt to read all barcodes from the image
                    results = reader.ReadBarCodes();
                }
                catch (ArgumentException ex) when (ex.Message.Contains("Image loading failed"))
                {
                    Console.WriteLine($"Unable to load image: {file}");
                    continue;
                }

                // Output each detected barcode's details
                foreach (BarCodeResult result in results)
                {
                    Console.WriteLine($"File: {Path.GetFileName(file)} | Type: {result.CodeTypeName} | Text: {result.CodeText} | Quality: {result.ReadingQuality}");
                }
            }
        }

        // Stop timing and report total elapsed time
        stopwatch.Stop();
        Console.WriteLine($"Total processing time: {stopwatch.Elapsed.TotalSeconds:F3} seconds");

        // Clean up temporary files and folder
        try
        {
            foreach (string file in generatedFiles)
            {
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
            }
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup failures should not affect program exit
        }
    }
}