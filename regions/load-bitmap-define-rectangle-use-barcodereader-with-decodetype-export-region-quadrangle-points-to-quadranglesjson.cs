// Title: Export barcode region quadrangle points to JSON
// Description: Demonstrates loading an image, scanning for QR and Code128 barcodes within a specified rectangle, and exporting the detected barcode region corner coordinates to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode reading and region detection category. It showcases the BarCodeReader class with DecodeType filters to locate barcodes, retrieve their Region data, and process the quadrangle points. Typical scenarios include extracting barcode locations for further image processing, UI overlay, or analytics. Developers often need to read specific barcode types from a defined area and export positional information for downstream workflows.
// Prompt: Load bitmap, define Rectangle, use BarCodeReader with DecodeType, export region quadrangle points to quadrangles.json.
// Tags: barcode, qr, code128, region, quadrangle, json, export, aspose.barcode, reading, detection

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that reads QR and Code128 barcodes from a defined image region
/// and writes the detected region quadrangle points to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads or creates a sample image, defines a target rectangle,
    /// reads barcodes within that area, and exports the region points to quadrangles.json.
    /// </summary>
    static void Main()
    {
        // Path to the source image
        string imagePath = "sample.png";

        // Create a sample QR code image if it does not already exist
        if (!File.Exists(imagePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample"))
            {
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Define the rectangular area (in pixels) to search for barcodes
        var targetRect = new Rectangle(0, 0, 200, 200);

        // Collection to hold quadrangle points for each detected barcode
        var quadrangles = new List<List<PointDto>>();

        // Load the bitmap and initialize the reader with the target rectangle and desired decode types
        using (var bitmap = new Bitmap(imagePath))
        using (var reader = new BarCodeReader(bitmap, targetRect, DecodeType.QR, DecodeType.Code128))
        {
            // Iterate through all detected barcodes
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Extract the corner points of the barcode region
                var points = result.Region.Points;
                var pointList = new List<PointDto>();

                // Convert each point to a simple DTO for JSON serialization
                foreach (var pt in points)
                {
                    pointList.Add(new PointDto(pt.X, pt.Y));
                }

                quadrangles.Add(pointList);
            }
        }

        // Serialize the quadrangle data to a formatted JSON file
        string jsonPath = "quadrangles.json";
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(jsonPath, JsonSerializer.Serialize(quadrangles, jsonOptions));

        // Inform the user about the export result
        Console.WriteLine($"Exported {quadrangles.Count} quadrangle(s) to {jsonPath}");
    }

    /// <summary>
    /// Simple data transfer object representing a point with X and Y coordinates.
    /// </summary>
    private struct PointDto
    {
        public float X { get; }
        public float Y { get; }

        public PointDto(float x, float y)
        {
            X = x;
            Y = y;
        }
    }
}