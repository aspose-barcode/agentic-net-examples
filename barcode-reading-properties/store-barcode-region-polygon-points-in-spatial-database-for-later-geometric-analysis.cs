// Title: Store QR barcode region polygon points in JSON for spatial analysis
// Description: Generates a QR barcode, reads its region polygon points, and saves them to a JSON file for later geometric processing.
// Category-Description: This example demonstrates Aspose.BarCode generation and recognition workflows. It uses BarcodeGenerator to create a barcode image and BarCodeReader to decode it, extracting the Region.Points polygon. Developers often need to persist these coordinates for spatial databases, GIS analysis, or custom rendering. Key API classes include BarcodeGenerator, BarCodeReader, BarCodeResult, and related geometry types.
// Prompt: Store barcode region polygon points in a spatial database for later geometric analysis.
// Tags: qr, barcode, region, polygon, json, spatial, aspose.barcode, generation, recognition

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a QR barcode, extract its region polygon points,
/// and serialize those points to a JSON file for later spatial analysis.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary QR barcode image,
    /// reads the barcode to obtain region points, and writes the data to JSON.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample barcode image.
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "sample_qr.png");

        // Generate a QR barcode image and save it as PNG.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Prepare a collection to hold barcode region records.
        var records = new List<BarcodeRegionRecord>();

        // Verify that the barcode image was created before attempting to read it.
        if (File.Exists(barcodePath))
        {
            // Initialize the barcode reader for QR codes.
            using (var reader = new BarCodeReader(barcodePath, DecodeType.QR))
            {
                // Iterate over all detected barcodes (typically one in this example).
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Convert the region points to a serializable DTO list.
                    var points = new List<PointDto>();
                    foreach (Point pt in result.Region.Points)
                    {
                        points.Add(new PointDto { X = pt.X, Y = pt.Y });
                    }

                    // Add a new record containing the file name and its polygon points.
                    records.Add(new BarcodeRegionRecord
                    {
                        FileName = Path.GetFileName(barcodePath),
                        Points = points
                    });
                }
            }
        }
        else
        {
            Console.WriteLine("Barcode image not found: " + barcodePath);
        }

        // Serialize the collection of records to a formatted JSON file.
        string jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode_regions.json");
        string json = JsonSerializer.Serialize(records, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(jsonPath, json);
        Console.WriteLine("Region points saved to: " + jsonPath);
    }
}

/// <summary>
/// Represents a barcode image file and its associated polygon points.
/// </summary>
class BarcodeRegionRecord
{
    /// <summary>
    /// Name of the barcode image file.
    /// </summary>
    public string FileName { get; set; }

    /// <summary>
    /// List of points defining the barcode region polygon.
    /// </summary>
    public List<PointDto> Points { get; set; }
}

/// <summary>
/// Simple DTO for a 2D point used in JSON serialization.
/// </summary>
class PointDto
{
    /// <summary>
    /// X coordinate of the point.
    /// </summary>
    public int X { get; set; }

    /// <summary>
    /// Y coordinate of the point.
    /// </summary>
    public int Y { get; set; }
}