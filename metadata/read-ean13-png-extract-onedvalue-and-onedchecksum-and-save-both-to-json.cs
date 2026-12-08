// Title: Extract EAN13 barcode value and checksum and save to JSON
// Description: This example reads an EAN13 barcode image, extracts the decoded numeric value and its checksum, and writes them to a JSON file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition using BarCodeReader and DecodeType.EAN13. The example shows how to load an image, decode a OneD barcode, access the Extended.OneD.Value and Extended.OneD.CheckSum properties, and serialize the metadata to JSON. Ideal for developers building inventory, logistics, or retail solutions that need to programmatically retrieve barcode details.
// Prompt: Read the EAN13 PNG, extract OneD.Value and OneD.CheckSum and save both to JSON.
// Tags: ean13, barcode, extraction, json, aspose.barcode, oned, checksum

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Reads an EAN13 barcode image, extracts its value and checksum, and saves the data as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs file validation, barcode decoding, and JSON output.
    /// </summary>
    static void Main()
    {
        // Build full paths for input image and output JSON file
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "EAN13.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ean13_metadata.json");

        // Verify that the input PNG file exists
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the barcode reader for EAN13 decoding
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.EAN13))
        {
            // Attempt to read all barcodes from the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Use the first detected barcode (typical for single-barcode images)
            var result = results[0];

            // Extract the numeric value and checksum from the OneD extended data
            var value = result.Extended.OneD.Value;
            var checksum = result.Extended.OneD.CheckSum;

            // Prepare an anonymous object for JSON serialization
            var jsonObject = new
            {
                Value = value,
                CheckSum = checksum
            };

            // Serialize the object with indentation for readability
            string json = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON string to the output file
            File.WriteAllText(outputPath, json);

            // Notify the user of successful operation
            Console.WriteLine($"Metadata saved to: {outputPath}");
        }
    }
}