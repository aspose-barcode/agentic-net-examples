// Title: Extract Structured Append QR Metadata and Export to JSON
// Description: This example reads a QR code image, extracts Structured Append metadata for QR symbols that are part of an eight‑symbol sequence, and writes the collected information to a JSON file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition for QR codes, focusing on the QR extended properties such as Structured Append. The example uses BarCodeReader with DecodeType.QR, accesses the Extended.QR object, and processes metadata commonly needed when handling multi‑symbol QR codes. Ideal for developers needing to parse batch QR data, validate sequence information, or integrate QR metadata into downstream systems.
// Prompt: Read the QR PNG, extract StructuredAppend metadata for count eight and export to JSON.
// Tags: qr, structuredappend, metadata, json, aspose.barcode, barcode-recognition, export

using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Represents the extracted metadata for a QR code that participates in Structured Append.
/// </summary>
class QrMetadata
{
    public string CodeTypeName { get; set; }
    public string CodeText { get; set; }
    public int BarCodesQuantity { get; set; }
    public int BarCodeIndex { get; set; }
    public int ParityData { get; set; }
}

/// <summary>
/// Reads a QR code image, filters Structured Append entries with a quantity of eight,
/// and exports the gathered metadata to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Application entry point.
    /// </summary>
    static void Main()
    {
        // Path to the input QR code image.
        string imagePath = "qr.png";

        // Verify that the image file exists before proceeding.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for QR codes.
        using (var reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            // Collection to hold metadata for qualifying QR symbols.
            var metadataList = new List<QrMetadata>();

            // Iterate through all detected barcodes in the image.
            foreach (var result in reader.ReadBarCodes())
            {
                // Access QR‑specific extended information.
                var qrExt = result.Extended.QR;
                int quantity = qrExt.StructuredAppendModeBarCodesQuantity;

                // Process only QR symbols that are part of an eight‑symbol Structured Append sequence.
                if (quantity == 8)
                {
                    // Populate a metadata object with relevant properties.
                    var meta = new QrMetadata
                    {
                        CodeTypeName = result.CodeTypeName,
                        CodeText = result.CodeText,
                        BarCodesQuantity = quantity,
                        BarCodeIndex = qrExt.StructuredAppendModeBarCodeIndex,
                        ParityData = qrExt.StructuredAppendModeParityData
                    };
                    metadataList.Add(meta);
                }
            }

            // Serialize the collected metadata to a formatted JSON string.
            string json = JsonSerializer.Serialize(metadataList, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON output to a file.
            string outputPath = "qr_metadata.json";
            File.WriteAllText(outputPath, json);

            // Inform the user of the successful export.
            Console.WriteLine($"Metadata exported to {outputPath}");
        }
    }
}