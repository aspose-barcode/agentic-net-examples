// Title: Generate Summary Report of Average Barcode Recognition Confidence per Preset
// Description: This example creates sample barcode images, runs recognition using different quality presets, and calculates the average confidence score for each preset.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition workflows, focusing on QualitySettings to control recognition performance. It shows how to generate barcodes, read them with various presets, and aggregate results—common tasks for developers testing barcode scanning accuracy across different configurations. Ideal for building automated test suites or performance benchmarks.
// Prompt: Generate a summary report showing average confidence per preset across a test image set.
// Tags: barcode symbology, recognition, confidence, qualitysettings, summary report, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate barcodes, recognize them with different quality presets,
/// and compute the average confidence for each preset.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates sample barcodes, evaluates them with various
    /// <see cref="QualitySettings"/>, and prints a summary of average confidence scores.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for sample barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate sample barcode images of different symbologies
        var sampleBarcodes = new List<(BaseEncodeType encodeType, string codeText)>
        {
            (EncodeTypes.Code128, "SampleCode128"),
            (EncodeTypes.QR, "SampleQR"),
            (EncodeTypes.DataMatrix, "SampleDM"),
            (EncodeTypes.Aztec, "SampleAztec")
        };

        var imagePaths = new List<string>();
        foreach (var (encodeType, codeText) in sampleBarcodes)
        {
            string filePath = Path.Combine(tempFolder, $"{encodeType.TypeName}_{codeText}.png");
            using (var generator = new BarcodeGenerator(encodeType, codeText))
            {
                // Save each barcode as a PNG image
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            imagePaths.Add(filePath);
        }

        // Define the recognition presets to evaluate
        var presets = new Dictionary<string, QualitySettings>
        {
            { "HighPerformance", QualitySettings.HighPerformance },
            { "NormalQuality", QualitySettings.NormalQuality },
            { "HighQuality", QualitySettings.HighQuality },
            { "MaxQuality", QualitySettings.MaxQuality }
        };

        Console.WriteLine("Average Confidence per Recognition Preset:");
        // Iterate over each preset and calculate average confidence
        foreach (var presetEntry in presets)
        {
            string presetName = presetEntry.Key;
            QualitySettings preset = presetEntry.Value;

            int totalConfidenceScore = 0;
            int totalResults = 0;

            // Process each generated barcode image
            foreach (string imagePath in imagePaths)
            {
                if (!File.Exists(imagePath))
                {
                    Console.WriteLine($"File not found: {imagePath}");
                    continue;
                }

                using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
                {
                    // Apply the current quality preset
                    reader.QualitySettings = preset;
                    BarCodeResult[] results = reader.ReadBarCodes();

                    // Accumulate confidence scores
                    foreach (BarCodeResult result in results)
                    {
                        int score = result.Confidence == BarCodeConfidence.Strong ? 2 :
                                    result.Confidence == BarCodeConfidence.Moderate ? 1 : 0;
                        totalConfidenceScore += score;
                        totalResults++;
                    }
                }
            }

            // Compute and display the average confidence for the preset
            double averageConfidence = totalResults > 0 ? (double)totalConfidenceScore / totalResults : 0.0;
            Console.WriteLine($"{presetName}: Average Confidence = {averageConfidence:F2} (based on {totalResults} results)");
        }

        // Clean up temporary files and folder
        try
        {
            foreach (string file in imagePaths)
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
            // Ignored - cleanup failure should not affect program exit
        }
    }
}