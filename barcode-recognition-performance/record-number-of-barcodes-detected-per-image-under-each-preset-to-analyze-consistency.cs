// Title: Barcode Detection Count per Image Across Quality Presets
// Description: Demonstrates generating sample barcodes, applying different quality presets during recognition, and reporting the number of barcodes detected in each image.
// Category-Description: Shows how to use Aspose.BarCode's BarcodeGenerator to create barcodes and BarCodeReader with QualitySettings presets to recognize them. Typical use cases include batch processing, performance tuning, and consistency checks across different recognition settings. Developers often need to compare detection results when adjusting quality levels for speed versus accuracy.
// Prompt: Record the number of barcodes detected per image under each preset to analyze consistency.
// Tags: barcode, detection, qualitysettings, batch, aspose.barcode, csharp, barcoderecognition, barcodegeneration

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Generates sample barcode images, reads them using various quality presets,
/// and outputs the count of detected barcodes per image for each preset.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary barcode images, iterates over
    /// quality presets, reads each image, and prints detection counts.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for generated images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // List to hold paths of generated barcode images
        var imageFiles = new List<string>();

        // ---- Generate Code128 barcode ----
        string code128Path = Path.Combine(tempFolder, "code128.png");
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ABC123"))
        {
            generator.Save(code128Path, BarCodeImageFormat.Png);
        }
        imageFiles.Add(code128Path);

        // ---- Generate QR code ----
        string qrPath = Path.Combine(tempFolder, "qr.png");
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            generator.Save(qrPath, BarCodeImageFormat.Png);
        }
        imageFiles.Add(qrPath);

        // ---- Generate DataMatrix barcode ----
        string dmPath = Path.Combine(tempFolder, "datamatrix.png");
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "DM-001"))
        {
            generator.Save(dmPath, BarCodeImageFormat.Png);
        }
        imageFiles.Add(dmPath);

        // Define the quality presets to evaluate
        string[] presetNames = { "HighPerformance", "NormalQuality", "HighQuality", "MaxQuality" };

        // Process each preset and report detection counts per image
        foreach (string presetName in presetNames)
        {
            Console.WriteLine($"Preset: {presetName}");
            foreach (string filePath in imageFiles)
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"  File not found: {Path.GetFileName(filePath)}");
                    continue;
                }

                // Initialize the reader for all supported barcode types
                using (var reader = new BarCodeReader(filePath, DecodeType.AllSupportedTypes))
                {
                    // Apply the current quality preset
                    switch (presetName)
                    {
                        case "HighPerformance":
                            reader.QualitySettings = QualitySettings.HighPerformance;
                            break;
                        case "NormalQuality":
                            reader.QualitySettings = QualitySettings.NormalQuality;
                            break;
                        case "HighQuality":
                            reader.QualitySettings = QualitySettings.HighQuality;
                            break;
                        case "MaxQuality":
                            reader.QualitySettings = QualitySettings.MaxQuality;
                            break;
                    }

                    // Perform barcode detection
                    BarCodeResult[] results = reader.ReadBarCodes();
                    int count = results.Length;
                    Console.WriteLine($"  {Path.GetFileName(filePath)}: {count} barcode(s) detected");
                }
            }
        }

        // Optional cleanup: delete the temporary folder and its contents
        // Directory.Delete(tempFolder, true);
    }
}