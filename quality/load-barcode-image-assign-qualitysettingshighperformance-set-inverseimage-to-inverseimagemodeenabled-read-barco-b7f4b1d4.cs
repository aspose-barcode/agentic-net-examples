// Title: Read QR barcode with high-performance settings and output confidence to JSON
// Description: Demonstrates loading a generated QR barcode image, configuring the reader for high‑performance processing with inverse image handling, extracting barcode data, and serializing confidence values to JSON.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showcasing how to create a barcode using BarcodeGenerator, read it with BarCodeReader, and apply QualitySettings for performance optimization. Developers often need to generate barcodes, decode them under various image conditions, and export results in common formats such as JSON for downstream processing.
// Prompt: Load a barcode image, assign QualitySettings.HighPerformance, set InverseImage to InverseImageMode.Enabled, read barcodes, and write confidence enumeration values to JSON.
// Tags: qr, barcode, generation, recognition, highperformance, inverseimage, json, confidence, aspose.barcode

using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a QR barcode, reads it with high‑performance settings,
/// and outputs the decoded information along with confidence values in JSON format.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the sample barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "sample.png");

        // Generate a sample QR barcode image
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample123"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify the image exists before processing
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Barcode image not found.");
            return;
        }

        // Read barcodes with specified quality settings
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Configure reader for high performance and enable inverse image handling
            reader.QualitySettings = QualitySettings.HighPerformance;
            reader.QualitySettings.InverseImage = InverseImageMode.Enabled;

            // Perform barcode detection
            BarCodeResult[] results = reader.ReadBarCodes();

            // Prepare a collection to hold serializable output objects
            var output = new List<object>();
            foreach (var result in results)
            {
                output.Add(new
                {
                    CodeText = result.CodeText,
                    CodeTypeName = result.CodeTypeName,
                    Confidence = result.Confidence.ToString()
                });
            }

            // Serialize the results to formatted JSON and write to console
            string json = JsonSerializer.Serialize(output, new JsonSerializerOptions { WriteIndented = true });
            Console.WriteLine(json);
        }

        // Clean up temporary files
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}