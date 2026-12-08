// Title: Read Code128 barcode, extract data portions, and output JSON
// Description: Generates a Code128 barcode image, reads the barcode, iterates over its Code128DataPortions to collect sub‑type and data, and writes the results to a formatted JSON file.
// Category-Description: This example demonstrates Aspose.BarCode generation and recognition for Code128 symbology. It showcases the use of BarcodeGenerator to create a barcode, BarCodeReader to decode it, and the Extended.Code128 API to access detailed data portions. Developers working with barcode data extraction, validation, or integration into downstream systems often need to parse these portions and serialize them for further processing.
// Prompt: Read the Code128 PNG, iterate Code128DataPortions to collect sub‑type and data and write to JSON.
// Tags: barcode, code128, data extraction, json, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a Code128 barcode, reading its data portions, and exporting the information to JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it, extracts Code128 data portions, and writes them to a JSON file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the generated image and JSON output.
        string tempFolder = Path.Combine(Path.GetTempPath(), "Code128Sample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the barcode image and the resulting JSON.
        string imagePath = Path.Combine(tempFolder, "code128.png");
        string jsonPath = Path.Combine(tempFolder, "result.json");

        // Generate a Code128 barcode image with a specific X-dimension.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Aspose1234"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Barcode image not found: " + imagePath);
            return;
        }

        // Prepare a collection to hold extracted data portions.
        var portions = new List<PortionInfo>();

        // Read the barcode image and extract Code128 data portions.
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Ensure the extended Code128 information is available.
                if (result?.Extended?.Code128?.Code128DataPortions != null)
                {
                    // Iterate over each data portion and store its sub‑type and data.
                    foreach (Code128DataPortion portion in result.Extended.Code128.Code128DataPortions)
                    {
                        portions.Add(new PortionInfo
                        {
                            SubType = portion.Code128SubType.ToString(),
                            Data = portion.Data
                        });
                    }
                }
            }
        }

        // Serialize the collected portions to a formatted JSON string.
        string json = JsonSerializer.Serialize(portions, new JsonSerializerOptions { WriteIndented = true });

        // Write the JSON output to the designated file.
        File.WriteAllText(jsonPath, json);

        Console.WriteLine("JSON written to: " + jsonPath);
    }

    /// <summary>
    /// Simple DTO representing a Code128 data portion with its sub‑type and raw data.
    /// </summary>
    class PortionInfo
    {
        public string SubType { get; set; }
        public string Data { get; set; }
    }
}