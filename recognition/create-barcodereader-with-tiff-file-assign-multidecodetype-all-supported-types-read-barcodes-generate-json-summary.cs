// Title: Read all barcodes from a TIFF image and output JSON summary
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to scan a TIFF file for any supported barcode symbology and serialize the results to JSON.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the BarCodeReader class with DecodeType.AllSupportedTypes for multi‑symbology detection. Typical use cases include batch processing of scanned documents, inventory verification, and automated data extraction where multiple barcode types may be present. Developers often need to iterate over detected barcodes and export the information in a consumable format such as JSON.
// Prompt: Create BarCodeReader with TIFF file, assign MultiDecodeType all supported types, read barcodes, generate JSON summary.
// Tags: barcode, tiff, multidecode, json, aspose.barcode, barcodereader, decodeallsupportedtypes

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads all supported barcodes from a TIFF file
/// and prints a JSON array containing each barcode's type and text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the TIFF, extracts barcodes using BarCodeReader with
    /// DecodeType.AllSupportedTypes, and writes the results as formatted JSON.
    /// </summary>
    static void Main()
    {
        // Path to the source TIFF image
        string tiffPath = "sample.tiff";

        // Verify that the file exists before attempting to read
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Collection to hold information about each detected barcode
        var barcodeInfos = new List<BarcodeInfo>();

        try
        {
            // Initialize BarCodeReader to decode all supported symbologies
            using (var reader = new BarCodeReader(tiffPath, DecodeType.AllSupportedTypes))
            {
                // Iterate through all detected barcodes
                foreach (var result in reader.ReadBarCodes())
                {
                    barcodeInfos.Add(new BarcodeInfo
                    {
                        CodeTypeName = result.CodeTypeName,
                        CodeText = result.CodeText
                    });
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode reading
            Console.WriteLine($"Error reading barcodes: {ex.Message}");
            return;
        }

        // Serialize the barcode information to a pretty‑printed JSON string
        string json = JsonSerializer.Serialize(barcodeInfos, new JsonSerializerOptions { WriteIndented = true });

        // Output the JSON summary to the console
        Console.WriteLine(json);
    }

    /// <summary>
    /// Simple DTO representing a detected barcode's type and decoded text.
    /// </summary>
    class BarcodeInfo
    {
        public string CodeTypeName { get; set; }
        public string CodeText { get; set; }
    }
}