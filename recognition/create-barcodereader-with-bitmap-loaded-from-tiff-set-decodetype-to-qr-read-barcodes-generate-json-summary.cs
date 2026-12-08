// Title: Read QR barcodes from a TIFF image and output JSON summary
// Description: Demonstrates loading a TIFF file into a Bitmap, using Aspose.BarCode's BarCodeReader to decode QR codes, and serializing the results to formatted JSON.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to work with the BarCodeReader class for image-based decoding. Typical use cases include batch processing of scanned documents, extracting QR data from multi-page TIFFs, and generating machine‑readable reports. Developers often need to load images, specify DecodeType, iterate over BarCodeResult objects, and export findings in common formats such as JSON.
// Prompt: Create BarCodeReader with Bitmap loaded from TIFF, set DecodeType to QR, read barcodes, generate JSON summary.
// Tags: barcode, qr, tiff, json, aspose.barcode, barcodereader, decoding, serialization

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Sample program that reads QR codes from a TIFF image using Aspose.BarCode and prints a JSON summary of the findings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the TIFF, decodes QR barcodes, and writes a formatted JSON report to the console.
    /// </summary>
    static void Main()
    {
        // Path to the source TIFF file
        string tiffPath = "sample.tiff";

        // Verify that the file exists before attempting to load it
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Load the TIFF image into a Bitmap object
        using (Bitmap bitmap = new Bitmap(tiffPath))
        {
            // Initialize the BarCodeReader for QR code decoding
            using (BarCodeReader reader = new BarCodeReader(bitmap, DecodeType.QR))
            {
                // Perform the barcode detection and retrieve all results
                BarCodeResult[] results = reader.ReadBarCodes();

                // Prepare a collection to hold the JSON-serializable summary objects
                var summary = new List<object>();

                // Iterate through each detected barcode and extract relevant information
                foreach (BarCodeResult result in results)
                {
                    var rect = result.Region.Rectangle;
                    var item = new
                    {
                        Type = result.CodeTypeName,
                        Text = result.CodeText,
                        Quality = result.ReadingQuality,
                        Region = new
                        {
                            X = rect.X,
                            Y = rect.Y,
                            Width = rect.Width,
                            Height = rect.Height
                        },
                        Angle = result.Region.Angle
                    };
                    summary.Add(item);
                }

                // Serialize the summary to a nicely indented JSON string
                string json = JsonSerializer.Serialize(summary, new JsonSerializerOptions { WriteIndented = true });

                // Output the JSON to the console
                Console.WriteLine(json);
            }
        }
    }
}