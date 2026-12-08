// Title: Decode PDF417 barcode from PNG using imported BarCodeReader settings and export to JSON
// Description: This example loads BarCodeReader configuration from an XML file, reads a PNG image containing PDF417 barcodes, decodes them, and writes the extracted CodeText values to a formatted JSON file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition workflow, focusing on importing reader settings (BarCodeReader.ImportFromXml), configuring decoding parameters (SetBarCodeReadType, QualitySettings), and processing image files. Typical use cases include batch decoding of scanned documents where reader settings are pre‑configured and results need to be persisted in a structured format such as JSON. Developers working with barcode scanning, image processing, or data extraction will often use BarCodeReader, DecodeType, and QualitySettings classes to fine‑tune performance and accuracy.
// Prompt: Restore BarCodeReader settings from supplied XML, then assign a supplied PNG file, set BarCodeReadType to DecodeType.Pdf417 using QualitySettings.HighPerformance, and save decoded CodeText values to JSON.
// Tags: pdf417, barcode decoding, json output, aspose.barcode, settings import, image processing

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that imports BarCodeReader settings from XML, decodes PDF417 barcodes in a PNG image,
/// and writes the decoded text values to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Expects optional command‑line arguments: XML settings path and PNG image path.
    /// </summary>
    /// <param name="args">Command‑line arguments.</param>
    static void Main(string[] args)
    {
        // Determine file paths, using defaults if arguments are missing.
        string xmlPath = args.Length > 0 ? args[0] : "reader.xml";
        string imagePath = args.Length > 1 ? args[1] : "barcode.png";
        string jsonOutputPath = "decoded.json";

        // Verify that the XML configuration file exists.
        if (!File.Exists(xmlPath))
        {
            Console.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Verify that the PNG image file exists.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Import BarCodeReader settings from the XML file.
        using (BarCodeReader reader = BarCodeReader.ImportFromXml(xmlPath))
        {
            // Assign the image to be processed.
            reader.SetBarCodeImage(imagePath);

            // Configure the reader to decode only PDF417 barcodes.
            reader.SetBarCodeReadType(DecodeType.Pdf417);

            // Optimize performance for high‑throughput scenarios.
            reader.QualitySettings = QualitySettings.HighPerformance;

            // Perform the barcode decoding operation.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Extract the CodeText from each decoded result.
            var codeTexts = new string[results.Length];
            for (int i = 0; i < results.Length; i++)
            {
                codeTexts[i] = results[i].CodeText;
            }

            // Serialize the extracted texts to a pretty‑printed JSON string.
            string json = JsonSerializer.Serialize(codeTexts, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON output to the specified file.
            File.WriteAllText(jsonOutputPath, json);

            Console.WriteLine($"Decoded {codeTexts.Length} barcode(s). JSON saved to {jsonOutputPath}");
        }
    }
}