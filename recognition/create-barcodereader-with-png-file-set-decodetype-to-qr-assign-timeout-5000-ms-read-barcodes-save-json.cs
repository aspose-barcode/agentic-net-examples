// Title: Read QR Code from PNG and Export Results to JSON
// Description: Demonstrates how to load a PNG image containing a QR code, decode it using Aspose.BarCode, and save the recognition results as a formatted JSON file.
// Category-Description: This example belongs to the Aspose.BarCode reading category, illustrating the use of BarCodeReader with specific DecodeType settings, timeout configuration, and result serialization. Developers working with barcode scanning, especially QR codes, often need to customize symbology filters, handle time‑outs, and export data for downstream processing. The key API classes shown are BarCodeReader, DecodeType, BarCodeResult, and System.Text.Json for JSON output.
// Prompt: Create BarCodeReader with PNG file, set DecodeType to QR, assign Timeout 5000 ms, read barcodes, save JSON.
// Tags: qr, barcode, reading, json, aspose.barcode, decode, timeout

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a QR code from a PNG image and exporting the results to JSON using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a sample QR code if needed, reads it, and writes the recognition results to a JSON file.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Path for the generated QR code image
        string imagePath = Path.Combine(tempFolder, "qr.png");

        // Generate a sample QR code image if it does not exist
        if (!File.Exists(imagePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
            {
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Verify the image file exists before reading
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Read barcodes from the image, targeting QR symbology and setting a timeout
        using (var reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            reader.Timeout = 5000; // timeout in milliseconds

            try
            {
                // Perform the recognition
                BarCodeResult[] results = reader.ReadBarCodes();

                // Convert results to a simple serializable structure
                var simpleResults = new List<object>();
                foreach (var result in results)
                {
                    simpleResults.Add(new
                    {
                        result.CodeText,
                        result.CodeTypeName
                    });
                }

                // Serialize the results to formatted JSON
                string json = JsonSerializer.Serialize(simpleResults, new JsonSerializerOptions { WriteIndented = true });
                string jsonPath = Path.Combine(tempFolder, "result.json");
                File.WriteAllText(jsonPath, json);
                Console.WriteLine($"Recognition results saved to JSON: {jsonPath}");
            }
            catch (RecognitionAbortedException ex)
            {
                // Handle timeout or other abort scenarios
                Console.WriteLine($"Recognition aborted after timeout: {ex.Message}");
            }
        }
    }
}