// Title: Extract MacroPdf417 barcode metadata and save as JSON
// Description: Demonstrates reading a MacroPdf417 PNG image, extracting extended PDF417 parameters, and writing the barcode metadata to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on MacroPdf417 decoding. It showcases the use of BarCodeReader with DecodeType.MacroPdf417, accessing the Extended.Pdf417 properties, and serializing results with System.Text.Json. Developers working with high‑capacity barcodes often need to retrieve file‑level metadata such as segment IDs, timestamps, and sender/receiver information, which this sample illustrates.
// Prompt: Read the MacroPdf417 PNG, extract Pdf417ExtendedParameters and save metadata to JSON file.
// Tags: macro-pdf417, barcode recognition, metadata extraction, json output, aspose.barcode, csharp

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program to read a MacroPdf417 barcode image, extract extended parameters, and save them as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional input and output file paths, reads the barcode, extracts metadata, and writes JSON.
    /// </summary>
    /// <param name="args">[0] optional input image path, [1] optional output JSON path.</param>
    static void Main(string[] args)
    {
        // Determine input and output paths, using defaults if not provided
        string inputPath = args.Length > 0 ? args[0] : "MacroPdf417.png";
        string outputPath = args.Length > 1 ? args[1] : "MacroPdf417Metadata.json";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Prepare a list to hold metadata objects for each detected barcode
        var metadataList = new List<object>();

        // Initialize the barcode reader for MacroPdf417 symbology
        using (var reader = new BarCodeReader(inputPath, DecodeType.MacroPdf417))
        {
            // Iterate over all barcodes found in the image
            foreach (var result in reader.ReadBarCodes())
            {
                // Access the extended PDF417 parameters
                var ext = result.Extended.Pdf417;

                // Create an anonymous object containing the desired metadata fields
                var meta = new
                {
                    CodeTypeName = result.CodeTypeName,
                    CodeText = result.CodeText,
                    MacroPdf417FileID = ext.MacroPdf417FileID,
                    MacroPdf417SegmentID = ext.MacroPdf417SegmentID,
                    MacroPdf417SegmentsCount = ext.MacroPdf417SegmentsCount,
                    MacroPdf417FileName = ext.MacroPdf417FileName,
                    MacroPdf417Checksum = ext.MacroPdf417Checksum,
                    MacroPdf417FileSize = ext.MacroPdf417FileSize,
                    MacroPdf417TimeStamp = ext.MacroPdf417TimeStamp,
                    MacroPdf417Addressee = ext.MacroPdf417Addressee,
                    MacroPdf417Sender = ext.MacroPdf417Sender,
                    MacroPdf417Terminator = ext.MacroPdf417Terminator,
                    IsLinked = ext.IsLinked,
                    IsCode128Emulation = ext.IsCode128Emulation,
                    IsReaderInitialization = ext.IsReaderInitialization
                };

                // Add the metadata object to the collection
                metadataList.Add(meta);
            }
        }

        // Serialize the metadata collection to a formatted JSON string
        string json = JsonSerializer.Serialize(metadataList, new JsonSerializerOptions { WriteIndented = true });

        // Write the JSON output to the specified file
        File.WriteAllText(outputPath, json);

        // Inform the user that the operation completed successfully
        Console.WriteLine($"Metadata saved to {outputPath}");
    }
}