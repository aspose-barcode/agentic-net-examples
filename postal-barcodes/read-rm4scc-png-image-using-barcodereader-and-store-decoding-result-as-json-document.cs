// Title: Read RM4SCC barcode from PNG and output JSON
// Description: Demonstrates generating an RM4SCC barcode image, reading it with BarCodeReader, and saving the decoded information as a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to use BarcodeGenerator to create a barcode, BarCodeReader with a specific DecodeType to extract data, and System.Text.Json to serialize results. Developers working with barcode automation, data extraction, or integration pipelines often need to generate barcodes, read them from images, and store the decoded payload in structured formats such as JSON.
// Prompt: Read an RM4SCC PNG image using BarCodeReader and store the decoding result as a JSON document.
// Tags: rm4scc, barcode, generation, recognition, json, serialization, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating an RM4SCC barcode, reading it, and saving the decoded result as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, reads it, and writes decoding results to a JSON file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to hold the generated image and JSON output
        string tempFolder = Path.Combine(Path.GetTempPath(), "RM4SCCDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the barcode image and the resulting JSON document
        string imagePath = Path.Combine(tempFolder, "rm4scc.png");
        string jsonPath = Path.Combine(tempFolder, "result.json");

        // Generate a sample RM4SCC barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.RM4SCC, "1234567890"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Read the barcode from the generated image
        List<DecodedResult> decodedResults = new List<DecodedResult>();
        using (var reader = new BarCodeReader(imagePath, DecodeType.RM4SCC))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
            foreach (BarCodeResult result in results)
            {
                // Extract region information for debugging or further processing
                var regionRect = result.Region.Rectangle;
                var decoded = new DecodedResult
                {
                    CodeTypeName = result.CodeTypeName,
                    CodeText = result.CodeText,
                    ReadingQuality = result.ReadingQuality,
                    Region = $"X={regionRect.X},Y={regionRect.Y},Width={regionRect.Width},Height={regionRect.Height}"
                };
                decodedResults.Add(decoded);
            }
        }

        // Serialize the list of decoded results to a formatted JSON string
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(decodedResults, jsonOptions);
        File.WriteAllText(jsonPath, json);

        // Output the locations of the generated files
        Console.WriteLine($"Barcode image saved to: {imagePath}");
        Console.WriteLine($"Decoding result JSON saved to: {jsonPath}");
    }

    // Simple DTO to hold decoded barcode information for JSON serialization
    class DecodedResult
    {
        public string CodeTypeName { get; set; }
        public string CodeText { get; set; }
        public double ReadingQuality { get; set; }
        public string Region { get; set; }
    }
}