// Title: Barcode Image Recognition with Max Quality and Minimal X Dimension
// Description: Demonstrates loading a barcode image, configuring the reader for maximum quality, setting a minimal X dimension, recognizing all supported barcode types, and exporting the results to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It shows how to use BarCodeReader with QualitySettings, XDimensionMode, and DecodeType to achieve high‑quality detection across all supported symbologies. Typical use cases include batch processing of scanned barcodes where precise dimension handling and detailed result export (e.g., JSON) are required. Developers often need to adjust quality presets and dimension parameters to improve read rates on low‑resolution images.
// Prompt: Load a barcode image, use QualitySettings.MaxQuality, set MinimalXDimension to 1, set XDimension to XDimensionMode.UseMinimalXDimension, read barcodes, and save results to JSON.
// Tags: barcode recognition, quality settings, minimal x dimension, json output, aspose.barcode, c#

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode recognition with maximum quality settings and minimal X dimension, exporting results to JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads a barcode image, configures the reader, extracts barcode data, and writes results to a JSON file.
    /// </summary>
    /// <param name="args">Command‑line arguments: [0] input image path, [1] output JSON path.</param>
    static void Main(string[] args)
    {
        // Determine input barcode image path (use default sample if not provided)
        string inputPath = args.Length > 0 ? args[0] : "barcode.png";

        // Determine output JSON file path (use default if not provided)
        string outputPath = args.Length > 1 ? args[1] : "results.json";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Collection to hold recognition results
        List<BarcodeResultInfo> results = new List<BarcodeResultInfo>();

        // Initialize the barcode reader for all supported symbologies
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            // Apply the highest quality preset
            reader.QualitySettings = QualitySettings.MaxQuality;

            // Configure XDimension to use the minimal dimension mode
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;

            // Set the minimal X dimension to 1 pixel
            reader.QualitySettings.MinimalXDimension = 1f;

            // Perform barcode recognition
            BarCodeResult[] recognized = reader.ReadBarCodes();

            // Transform each raw result into a serializable DTO
            foreach (BarCodeResult result in recognized)
            {
                results.Add(new BarcodeResultInfo
                {
                    CodeText = result.CodeText,
                    CodeTypeName = result.CodeTypeName,
                    ReadingQuality = result.ReadingQuality
                });
            }
        }

        // Serialize the result list to formatted JSON
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(results, jsonOptions);

        // Write JSON output to the specified file
        File.WriteAllText(outputPath, json);

        Console.WriteLine($"Recognition completed. {results.Count} barcode(s) written to {outputPath}");
    }

    // Simple DTO for JSON serialization of barcode results
    class BarcodeResultInfo
    {
        public string CodeText { get; set; }
        public string CodeTypeName { get; set; }
        public double ReadingQuality { get; set; }
    }
}