// Title: Read Code128 barcode from JPEG and export results to JSON
// Description: This example generates a Code128 barcode image in JPEG format, reads it using BarCodeReader, and saves the decoded information as a formatted JSON file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation and recognition workflows. It shows how to use BarcodeGenerator to create an image, BarCodeReader with a specific DecodeType to recognize barcodes, and System.Text.Json to serialize results. Typical for developers needing to automate barcode scanning, integrate barcode data into applications, or produce machine‑readable output for further processing.
// Prompt: Create BarCodeReader with JPEG file, set DecodeType to Code128, invoke ReadBarCodes, iterate FoundBarCodes, save JSON.
// Tags: code128, barcode, generation, recognition, json, jpeg, aspose.barcode, aspnet

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode generation, recognition, and JSON export using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode image, reads it, and writes the results to a JSON file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated image and the output JSON
        string imagePath = Path.Combine(tempFolder, "sample.jpg");
        string jsonPath = Path.Combine(tempFolder, "result.json");

        // Generate a Code128 barcode image (JPEG)
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Jpeg);
        }

        // Verify that the image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize BarCodeReader to decode only Code128 barcodes from the JPEG file
        BaseDecodeType decodeType = DecodeType.Code128;
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            // Perform the barcode recognition
            reader.ReadBarCodes();

            // Collect recognition results into a list of anonymous objects
            var results = new List<object>();
            foreach (var result in reader.FoundBarCodes)
            {
                results.Add(new
                {
                    result.CodeText,
                    result.CodeTypeName,
                    result.ReadingQuality
                });
            }

            // Serialize the results list to a formatted JSON string
            string json = JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON output to the designated file
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"Recognition results saved to: {jsonPath}");
        }
    }
}