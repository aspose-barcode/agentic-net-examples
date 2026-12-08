// Title: Extract DataMatrix Metadata and Export to JSON
// Description: Demonstrates reading a DataMatrix PNG, extracting the IsReaderProgramming flag and StructuredAppendFileId, and saving the information as a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on DataMatrix decoding and extended metadata extraction. It showcases the use of BarCodeReader, BarCodeResult, and the Extended.DataMatrix properties to retrieve low‑level barcode information. Developers often need to read such metadata for inventory systems, document processing, or custom validation workflows, and then serialize it for downstream consumption.
// Prompt: Read the DataMatrix PNG, extract IsReaderProgramming and StructuredAppendFileId and write to JSON.
// Tags: datamatrix, barcode, metadata, json, aspose.barcode, extraction, serialization

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a DataMatrix image, extracting specific metadata, and writing it to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Reads the DataMatrix PNG, extracts IsReaderProgramming and StructuredAppendFileId,
    /// and writes the collected metadata to a JSON file.
    /// </summary>
    static void Main()
    {
        // Define the path to the DataMatrix PNG file (adjust if necessary)
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix.png");
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        // Prepare a list that will hold the extracted metadata objects
        var metadataList = new List<Metadata>();

        // Specify the decode type for DataMatrix barcodes
        BaseDecodeType decodeType = DecodeType.DataMatrix;

        // Open a barcode reader for the image and iterate over all detected barcodes
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Map the required extended DataMatrix properties to a simple POCO
                var meta = new Metadata
                {
                    IsReaderProgramming = result.Extended.DataMatrix.IsReaderProgramming,
                    StructuredAppendFileId = result.Extended.DataMatrix.StructuredAppendFileId
                };
                metadataList.Add(meta);
            }
        }

        // Convert the metadata list to a formatted JSON string
        string json = JsonSerializer.Serialize(metadataList, new JsonSerializerOptions { WriteIndented = true });

        // Write the JSON output to a file in the current directory
        string jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "metadata.json");
        File.WriteAllText(jsonPath, json);

        Console.WriteLine($"Metadata written to {jsonPath}");
    }

    // Simple data transfer object for JSON serialization
    private class Metadata
    {
        public bool IsReaderProgramming { get; set; }
        public int StructuredAppendFileId { get; set; }
    }
}