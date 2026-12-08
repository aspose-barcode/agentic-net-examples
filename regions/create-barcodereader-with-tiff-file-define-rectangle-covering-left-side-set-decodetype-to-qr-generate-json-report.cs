// Title: Read QR Barcodes from a Specific Region of a TIFF Image and Output JSON Report
// Description: Demonstrates how to load a TIFF file, restrict barcode detection to a rectangular area on the left side, decode only QR codes, and serialize the results to a formatted JSON string.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with region‑of‑interest and DecodeType filtering. It shows how to work with Aspose.Drawing Bitmap, define a Rectangle, and generate a JSON report of detected barcodes—common tasks for developers needing selective scanning and structured output.
// Prompt: Create BarCodeReader with TIFF file, define Rectangle covering left side, set DecodeType to QR, generate JSON report.
// Tags: barcode, qr, tiff, region, json, aspose.barcode, aspose.drawing, barcodereader, decode type, report

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates reading QR barcodes from a defined region of a TIFF image and producing a JSON report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Loads the image, configures the reader, and writes the JSON report to the console.
    /// </summary>
    static void Main()
    {
        // Path to the source TIFF file
        string tiffPath = "sample.tif";

        // Verify that the file exists before proceeding
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Define a rectangle covering the left side of the image (region of interest)
        Rectangle leftRegion = new Rectangle(0, 0, 200, 200);

        // Load the TIFF image into a bitmap
        using (Bitmap bitmap = new Bitmap(tiffPath))
        {
            // Initialize BarCodeReader to scan only QR codes within the specified rectangle
            using (BarCodeReader reader = new BarCodeReader(bitmap, leftRegion, DecodeType.QR))
            {
                // Perform the barcode detection
                var results = reader.ReadBarCodes();

                // Build an anonymous object representing the report structure
                var report = new
                {
                    File = tiffPath,
                    DecodeType = DecodeType.QR.ToString(),
                    Barcodes = Array.ConvertAll(results, r => new
                    {
                        Type = r.CodeTypeName,
                        Text = r.CodeText,
                        Region = new
                        {
                            X = r.Region.Rectangle.X,
                            Y = r.Region.Rectangle.Y,
                            Width = r.Region.Rectangle.Width,
                            Height = r.Region.Rectangle.Height,
                            Angle = r.Region.Angle
                        }
                    })
                };

                // Serialize the report to an indented JSON string
                string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });

                // Output the JSON report to the console
                Console.WriteLine(json);
            }
        }
    }
}