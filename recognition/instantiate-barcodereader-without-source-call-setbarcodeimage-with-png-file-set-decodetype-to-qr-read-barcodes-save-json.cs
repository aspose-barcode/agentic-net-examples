// Title: Read QR Code from Generated PNG and Export Results to JSON
// Description: This example generates a QR barcode image, reads it using BarCodeReader, filters QR results, and saves the decoded data as a formatted JSON file.
// Category-Description: Aspose.BarCode examples for barcode generation and recognition. This collection showcases how to create barcodes with BarcodeGenerator, read them with BarCodeReader, and process results for common scenarios such as data export. Developers often need to generate barcodes on the fly, decode them from images, and integrate the decoded information into applications or services, typically using classes like BarcodeGenerator, BarCodeReader, BarCodeResult, and JSON serialization utilities.
/// Prompt: Instantiate BarCodeReader without source, call SetBarCodeImage with PNG file, set DecodeType to QR, read barcodes, save JSON.
/// Tags: qr, barcode, reading, json, aspose.barcode, generation, recognition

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
/// Demonstrates generating a QR barcode, reading it, and exporting decoded data to JSON using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code image, reads it, filters QR results, and writes them to a JSON file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define paths for the generated PNG image and the resulting JSON file
        string imagePath = Path.Combine(tempDir, "qr.png");
        string jsonPath = Path.Combine(tempDir, "result.json");

        // ------------------------------------------------------------
        // Generate a QR barcode image and save it as PNG
        // ------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Text"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // ------------------------------------------------------------
        // Read barcodes from the generated image using BarCodeReader
        // ------------------------------------------------------------
        using (BarCodeReader reader = new BarCodeReader())
        {
            // Load the PNG image into the reader
            reader.SetBarCodeImage(imagePath);

            // The API does not provide a method to set DecodeType after construction.
            // Therefore, read all detected barcodes and filter for QR codes.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Collect only QR code results into a list of anonymous objects
            var qrResults = new List<object>();
            foreach (BarCodeResult result in results)
            {
                if (string.Equals(result.CodeTypeName, "QR", StringComparison.OrdinalIgnoreCase))
                {
                    qrResults.Add(new
                    {
                        CodeType = result.CodeTypeName,
                        CodeText = result.CodeText
                    });
                }
            }

            // ------------------------------------------------------------
            // Serialize the QR code results to a formatted JSON file
            // ------------------------------------------------------------
            string json = JsonSerializer.Serialize(qrResults, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"JSON saved to: {jsonPath}");
        }

        // Optional cleanup: delete the temporary directory and its contents
        // Directory.Delete(tempDir, true);
    }
}