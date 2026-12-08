// Title: Read barcode image with normal quality and export reading scores to JSON
// Description: Demonstrates loading a 1D barcode image, configuring the reader for normal quality, extracting barcode data and reading quality, and saving the results as a formatted JSON file.
// Category-Description: This example belongs to the Aspose.BarCode reading operations category. It showcases the use of BarCodeReader, QualitySettings, and DecodeType to recognize barcodes from images. Typical scenarios include batch processing of scanned documents, quality assessment of barcode captures, and integration with downstream systems that consume JSON data. Developers working with barcode recognition often need to adjust quality presets, handle multiple symbologies, and serialize results for reporting or analytics.
// Prompt: Load a supported 1D or postal barcode image, set QualitySettings.NormalQuality, read barcodes, and save reading quality scores in JSON.
// Tags: barcode, reading, quality, json, aspose.barcode, code128, normalquality, serialization

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a barcode, reading it with normal quality settings,
/// and exporting the reading results (including quality scores) to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a sample barcode, reads it,
    /// and writes the detection results with quality metrics to JSON.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for all generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the barcode image and the JSON output
        string barcodePath = Path.Combine(tempFolder, "sample_barcode.png");
        string jsonPath = Path.Combine(tempFolder, "reading_quality.json");

        // Generate a Code128 barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Ensure the barcode image was created before attempting to read it
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found: " + barcodePath);
            return;
        }

        // Prepare a list to hold reading results for JSON serialization
        var resultsList = new List<object>();

        // Initialize the barcode reader for all supported symbologies
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            // Apply the NormalQuality preset to balance speed and accuracy
            reader.QualitySettings = QualitySettings.NormalQuality;

            // Read all barcodes present in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Transform each result into an anonymous object with relevant fields
            foreach (BarCodeResult result in results)
            {
                resultsList.Add(new
                {
                    CodeType = result.CodeTypeName,
                    CodeText = result.CodeText,
                    ReadingQuality = result.ReadingQuality
                });
            }
        }

        // Serialize the results list to a pretty‑printed JSON string
        string json = JsonSerializer.Serialize(resultsList, new JsonSerializerOptions { WriteIndented = true });

        // Write the JSON output to the designated file
        File.WriteAllText(jsonPath, json);

        Console.WriteLine("Reading quality JSON saved to: " + jsonPath);
    }
}