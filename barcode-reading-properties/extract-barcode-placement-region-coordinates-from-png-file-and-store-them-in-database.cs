// Title: Extract barcode region coordinates from an image and serialize to JSON
// Description: Demonstrates how to read barcode placement information from a PNG file using Aspose.BarCode, then store the coordinates in a JSON file (as a placeholder for database storage).
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It showcases the BarCodeReader class to detect all supported barcode types, retrieve their region data (position, size, angle), and process the results. Typical use cases include inventory tracking, document processing, and quality control where precise barcode location is required. Developers often need to extract region metadata for further analysis or persistence in databases.
// Prompt: Extract barcode placement region coordinates from a PNG file and store them in a database.
// Tags: barcode, recognition, png, json, aspose.barcode, region, coordinates, database

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Represents a single barcode detection record, including its location and orientation within the source image.
/// </summary>
class BarcodeRegionRecord
{
    public string FileName { get; set; }
    public string CodeType { get; set; }
    public string CodeText { get; set; }
    public float X { get; set; }
    public float Y { get; set; }
    public float Width { get; set; }
    public float Height { get; set; }
    public double Angle { get; set; }
}

/// <summary>
/// Entry point for the barcode region extraction example.
/// </summary>
class Program
{
    /// <summary>
    /// Reads a PNG image, detects all barcodes, extracts their placement regions, and writes the data to a JSON file.
    /// </summary>
    /// <param name="args">Optional command‑line argument specifying the image file path.</param>
    static void Main(string[] args)
    {
        // Determine the image path: use the first argument if provided, otherwise default to "barcode.png".
        string imagePath = args.Length > 0 ? args[0] : "barcode.png";

        // Verify that the specified file exists before attempting processing.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        // Prepare a collection to hold detection results.
        var records = new List<BarcodeRegionRecord>();

        // Initialize the barcode reader to detect all supported barcode types in the image.
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Iterate over each detected barcode.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Extract the rectangular region that encloses the barcode.
                var rect = result.Region.Rectangle;

                // Populate a record with file info, barcode data, and region metrics.
                var record = new BarcodeRegionRecord
                {
                    FileName = Path.GetFileName(imagePath),
                    CodeType = result.CodeTypeName,
                    CodeText = result.CodeText,
                    X = rect.X,
                    Y = rect.Y,
                    Width = rect.Width,
                    Height = rect.Height,
                    Angle = result.Region.Angle
                };

                // Add the record to the collection.
                records.Add(record);

                // Output detection details to the console for immediate feedback.
                Console.WriteLine($"Detected {record.CodeType}: \"{record.CodeText}\" at X={record.X}, Y={record.Y}, W={record.Width}, H={record.Height}, Angle={record.Angle}");
            }
        }

        // Serialize the collection of records to a formatted JSON string.
        string jsonPath = "barcode_regions.json";
        string json = JsonSerializer.Serialize(records, new JsonSerializerOptions { WriteIndented = true });

        // Write the JSON data to a file (could be replaced with direct database insertion).
        File.WriteAllText(jsonPath, json);
        Console.WriteLine($"Saved {records.Count} record(s) to {jsonPath}");

        // In a real scenario, replace the JSON file with database storage (e.g., SQLite, SQL Server).
    }
}