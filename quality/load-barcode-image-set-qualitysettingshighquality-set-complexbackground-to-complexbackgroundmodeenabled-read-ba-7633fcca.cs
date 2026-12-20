// Title: Read barcode from image with high quality and complex background, export results to JSON
// Description: Demonstrates loading a barcode image, configuring high‑quality reading with complex background handling, extracting barcode data, and saving the results as a formatted JSON file.
// Category-Description: This example belongs to the Aspose.BarCode reading operations collection. It showcases the use of BarCodeReader, QualitySettings, and ComplexBackgroundMode to reliably decode barcodes from images with challenging backgrounds. Typical scenarios include inventory scanning, document processing, and quality‑controlled barcode verification where developers need to fine‑tune reading parameters and export results for downstream systems.
// Prompt: Load a barcode image, set QualitySettings.HighQuality, set ComplexBackground to ComplexBackgroundMode.Enabled, read barcodes, and export results to JSON file.
// Tags: code128, barcode-reading, json, aspose.barcode, aspose.barcode.recognition, qualitysettings, complexbackground

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode generation, high‑quality reading with complex background handling,
/// and exporting the decoded results to a JSON file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, reads it with enhanced settings,
    /// and writes the detection results to a JSON file.
    /// </summary>
    static void Main()
    {
        // Create a temporary working directory to store generated files.
        string workDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for the barcode image and the JSON output.
        string barcodePath = Path.Combine(workDir, "sample.png");
        string jsonPath = Path.Combine(workDir, "result.json");

        // Generate a sample Code128 barcode image.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created.
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found: " + barcodePath);
            return;
        }

        // Initialize the reader with all supported decode types.
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            // Configure high‑quality reading and enable complex background handling.
            reader.QualitySettings = QualitySettings.HighQuality;
            reader.QualitySettings.ComplexBackground = ComplexBackgroundMode.Enabled;

            // Perform barcode detection.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Transform detection results into a serializable collection.
            var output = new List<object>();
            foreach (BarCodeResult result in results)
            {
                output.Add(new
                {
                    CodeText = result.CodeText,
                    CodeTypeName = result.CodeTypeName,
                    ReadingQuality = result.ReadingQuality
                });
            }

            // Serialize the results to a formatted JSON string.
            string json = JsonSerializer.Serialize(output, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON output to the designated file.
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"Read {results.Length} barcode(s). JSON saved to: {jsonPath}");
        }
    }
}