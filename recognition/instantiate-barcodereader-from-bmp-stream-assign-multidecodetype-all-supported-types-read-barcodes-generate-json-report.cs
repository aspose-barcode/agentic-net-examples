// Title: Read Barcodes from BMP Stream and Output JSON Report
// Description: Demonstrates generating a Code128 barcode, reading it from a BMP memory stream using BarCodeReader, and serializing detection results to a formatted JSON report.
// Category-Description: This example belongs to the barcode recognition category of Aspose.BarCode, illustrating how to decode barcodes from image streams. It shows the use of BarCodeGenerator to create a barcode image, BarCodeReader with MultiDecodeType set to all supported types for flexible detection, extraction of barcode region data, and creation of a JSON report for downstream processing. Developers commonly need to batch‑process scanned images or streams, extract barcode information, and integrate results into other systems.
// Prompt: Instantiate BarCodeReader from BMP stream, assign MultiDecodeType all supported types, read barcodes, generate JSON report.
// Tags: barcode, barcode generation, barcode recognition, bmp, json, aspose.barcode, multidecodetype, stream

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Sample program that creates a barcode, reads it from a BMP stream, and outputs a JSON report of the detected barcodes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode, decodes it from a memory stream, and prints a JSON summary.
    /// </summary>
    static void Main()
    {
        // Generate a sample barcode and store it in a memory stream as BMP
        using (var memoryStream = new MemoryStream())
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
            {
                // Save the generated barcode image to the stream in BMP format
                generator.Save(memoryStream, BarCodeImageFormat.Bmp);
            }

            // Reset stream position so the reader starts at the beginning
            memoryStream.Position = 0;

            // Create a BarCodeReader from the BMP stream, detecting all supported types
            using (var reader = new BarCodeReader(memoryStream, DecodeType.AllSupportedTypes))
            {
                // Read all barcodes found in the image
                BarCodeResult[] results = reader.ReadBarCodes();

                var barcodeInfos = new List<object>();

                // Build a lightweight object for each detected barcode
                foreach (var result in results)
                {
                    var regionRect = result.Region.Rectangle;
                    var info = new
                    {
                        Type = result.CodeTypeName,
                        Text = result.CodeText,
                        Region = new
                        {
                            X = regionRect.X,
                            Y = regionRect.Y,
                            Width = regionRect.Width,
                            Height = regionRect.Height,
                            Angle = result.Region.Angle
                        }
                    };
                    barcodeInfos.Add(info);
                }

                // Wrap the collection in a top‑level object for JSON serialization
                var report = new { Barcodes = barcodeInfos };
                string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });

                // Output the formatted JSON to the console
                Console.WriteLine(json);
            }
        }
    }
}