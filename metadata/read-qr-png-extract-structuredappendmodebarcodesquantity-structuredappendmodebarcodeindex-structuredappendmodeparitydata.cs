// Title: Extract QR Structured Append Metadata and Export to JSON
// Description: Demonstrates reading a QR code image, extracting Structured Append mode properties, and saving them as a formatted JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on QR code decoding and extended QR metadata extraction. It showcases the use of BarCodeReader, DecodeType.QR, and the QR extended properties (StructuredAppendModeBarCodesQuantity, StructuredAppendModeBarCodeIndex, StructuredAppendModeParityData). Developers often need to retrieve such metadata for multi-part QR codes, validate data integrity, or integrate barcode information into downstream systems.
// Prompt: Read the QR PNG, extract StructuredAppendModeBarCodesQuantity, StructuredAppendModeBarCodeIndex, StructuredAppendModeParityData and export to JSON.
// Tags: qr,structuredappend,metadata,json,aspose.barcode,barcoderecognition

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Reads a QR code image, extracts Structured Append metadata, and writes it to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments; optionally the input image path.</param>
    static void Main(string[] args)
    {
        // Determine input file path: use first argument if provided, otherwise default to "qr.png".
        string inputPath = args.Length > 0 ? args[0] : "qr.png";

        // Verify that the specified file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Prepare a collection to hold metadata objects for each detected QR code.
        var metadataList = new List<object>();

        // Initialize the barcode reader for QR decoding.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.QR))
        {
            // Iterate through all QR code results found in the image.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Access the QR‑specific extended properties.
                var qrExt = result.Extended.QR;

                // Create an anonymous object containing the Structured Append metadata.
                var data = new
                {
                    StructuredAppendModeBarCodesQuantity = qrExt.StructuredAppendModeBarCodesQuantity,
                    StructuredAppendModeBarCodeIndex = qrExt.StructuredAppendModeBarCodeIndex,
                    StructuredAppendModeParityData = qrExt.StructuredAppendModeParityData
                };

                // Add the metadata object to the list.
                metadataList.Add(data);
            }
        }

        // Serialize the metadata list to a pretty‑printed JSON string.
        string json = JsonSerializer.Serialize(metadataList, new JsonSerializerOptions { WriteIndented = true });

        // Define the output file path and write the JSON content.
        string outputPath = "qr_metadata.json";
        File.WriteAllText(outputPath, json);

        // Inform the user that the operation completed successfully.
        Console.WriteLine($"Metadata written to {outputPath}");
    }
}