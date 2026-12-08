// Title: Read all barcodes from a JPEG and export results to CSV
// Description: Demonstrates loading a JPEG image, using BarCodeReader with DecodeType.AllSupportedTypes to detect every supported barcode, and writing the findings to an output CSV file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the BarCodeReader class for multi‑symbology detection. Typical use cases include batch processing of scanned documents, inventory verification, and data extraction where various barcode types may appear. Developers often need to read all supported symbologies and export results for downstream processing, which this snippet illustrates.
// Prompt: Load a JPEG file, configure BarCodeReader with DecodeType.AllSupportedTypes, read all barcodes, and export data to output.csv.
// Tags: barcode recognition, jpeg, decodeall, csv export, aspose.barcode, barcodereader, allsupportedtypes

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading all supported barcode types from a JPEG image and exporting the results to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional image path argument, reads barcodes, and writes them to output.csv.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument can specify the image file path.</param>
    static void Main(string[] args)
    {
        // Determine the image file to process: use the first argument if provided, otherwise default to "sample.jpg".
        string imagePath = args.Length > 0 ? args[0] : "sample.jpg";

        // Verify that the specified image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Prepare a collection to hold the barcode type and text for each detected barcode.
        var records = new List<(string CodeType, string CodeText)>();

        // Initialize BarCodeReader to scan the image for all supported barcode symbologies.
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Iterate through each detected barcode and store its type and decoded text.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                records.Add((result.CodeTypeName, result.CodeText));
            }
        }

        // Define the output CSV file path.
        string csvPath = "output.csv";

        // Write the collected barcode data to the CSV file.
        using (var writer = new StreamWriter(csvPath, false))
        {
            // Write CSV header.
            writer.WriteLine("CodeType,CodeText");

            // Write each record, escaping double quotes to ensure valid CSV formatting.
            foreach (var rec in records)
            {
                string typeEsc = rec.CodeType.Replace("\"", "\"\"");
                string textEsc = rec.CodeText.Replace("\"", "\"\"");
                writer.WriteLine($"\"{typeEsc}\",\"{textEsc}\"");
            }
        }

        // Inform the user of the successful export and the number of barcodes processed.
        Console.WriteLine($"Exported {records.Count} barcode(s) to {csvPath}");
    }
}