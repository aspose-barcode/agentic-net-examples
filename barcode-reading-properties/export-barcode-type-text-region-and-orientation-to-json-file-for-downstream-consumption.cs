// Title: Export barcode details to JSON
// Description: Generates a Code128 barcode, reads its properties, and exports the barcode type, text, region, and orientation to a JSON file for downstream consumption.
// Category-Description: This example demonstrates Aspose.BarCode generation and recognition APIs. It shows how to create a barcode image using BarcodeGenerator, read barcode metadata with BarCodeReader, and serialize the extracted information to JSON. Developers working with barcode automation often need to generate barcodes, extract their geometric data, and share it with other systems, making this pattern common in inventory, shipping, and document processing solutions.
// Prompt: Export barcode type, text, region, and orientation to a JSON file for downstream consumption.
// Tags: barcode, symbology, export, json, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a barcode, extracting its properties, and exporting them to JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a temporary folder, generates a barcode image, reads its details, and writes them to a JSON file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the barcode image and the JSON output
        string barcodePath = Path.Combine(tempFolder, "sample.png");
        string jsonPath = Path.Combine(tempFolder, "barcodeInfo.json");

        // Generate a Code128 barcode and save it as a PNG image
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // List to hold extracted barcode information for serialization
        var barcodeInfos = new List<BarcodeInfo>();

        // Read the generated barcode and collect required properties
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                var rect = result.Region.Rectangle;
                var info = new BarcodeInfo
                {
                    Type = result.CodeTypeName,
                    Text = result.CodeText,
                    Region = new RegionInfo
                    {
                        X = rect.X,
                        Y = rect.Y,
                        Width = rect.Width,
                        Height = rect.Height
                    },
                    Orientation = result.Region.Angle
                };
                barcodeInfos.Add(info);
            }
        }

        // Serialize the collected barcode information to a formatted JSON string
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(barcodeInfos, jsonOptions);
        File.WriteAllText(jsonPath, json);

        // Output the locations of the generated files for verification
        Console.WriteLine("Barcode image saved to: " + barcodePath);
        Console.WriteLine("JSON export saved to: " + jsonPath);
    }

    // Helper class representing the barcode data to be serialized
    class BarcodeInfo
    {
        public string Type { get; set; }
        public string Text { get; set; }
        public RegionInfo Region { get; set; }
        public double Orientation { get; set; }
    }

    // Helper class representing the rectangular region of the barcode
    class RegionInfo
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }
    }
}