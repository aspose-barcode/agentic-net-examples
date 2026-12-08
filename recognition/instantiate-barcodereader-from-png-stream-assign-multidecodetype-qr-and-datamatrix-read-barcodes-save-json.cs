// Title: Read QR and DataMatrix barcodes from a PNG stream and export results to JSON
// Description: This example creates a QR code image in memory, reads it using BarCodeReader configured for QR and DataMatrix symbologies, and writes the decoded information to a JSON file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition using BarCodeReader with multiple decode types. Shows how to generate a barcode image, read it from a stream, specify DecodeType enumeration for QR and DataMatrix, collect results, and serialize them to JSON. Useful for developers needing in‑memory barcode processing, multi‑symbology detection, and JSON output for further integration.
// Prompt: Instantiate BarCodeReader from PNG stream, assign MultiDecodeType QR and DataMatrix, read barcodes, save JSON.
// Tags: barcode, qrcode, datamatrix, read, multidecode, json, aspose.barcode, stream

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
/// Demonstrates generating a QR code, reading it (along with DataMatrix) from a memory stream,
/// and persisting the decoded results as a formatted JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code, reads barcodes from the generated image,
    /// and saves the read results to a JSON file in the current directory.
    /// </summary>
    static void Main()
    {
        // Generate a QR code image and store it in a memory stream.
        using (var qrStream = new MemoryStream())
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
            {
                // Save the generated QR code as PNG into the stream.
                generator.Save(qrStream, BarCodeImageFormat.Png);
            }

            // Reset stream position to the beginning for reading.
            qrStream.Position = 0;

            // Prepare a list to hold barcode read results.
            var results = new List<BarcodeReadResult>();

            // Initialize BarCodeReader to decode both QR and DataMatrix symbologies from the stream.
            using (var reader = new BarCodeReader(qrStream, DecodeType.QR, DecodeType.DataMatrix))
            {
                // Iterate through all detected barcodes.
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Capture the type name and decoded text for each barcode.
                    results.Add(new BarcodeReadResult
                    {
                        CodeTypeName = result.CodeTypeName,
                        CodeText = result.CodeText
                    });
                }
            }

            // Serialize the results list to a pretty‑printed JSON string.
            string json = JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });

            // Determine output file path in the current working directory.
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "result.json");

            // Write the JSON content to the file.
            File.WriteAllText(outputPath, json);

            // Inform the user where the results have been saved.
            Console.WriteLine($"Barcode read results saved to: {outputPath}");
        }
    }

    // Simple DTO for JSON serialization of barcode read results.
    private class BarcodeReadResult
    {
        public string CodeTypeName { get; set; }
        public string CodeText { get; set; }
    }
}