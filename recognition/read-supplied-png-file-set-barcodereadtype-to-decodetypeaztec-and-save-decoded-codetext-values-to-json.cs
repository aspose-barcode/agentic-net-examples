// Title: Decode Aztec barcodes from PNG and export results to JSON
// Description: This example reads a PNG image, extracts Aztec barcodes using Aspose.BarCode, and writes the decoded text values to a JSON file.
// Category-Description: Demonstrates barcode recognition with Aspose.BarCode's BarCodeReader, focusing on Aztec symbology. Typical use cases include batch processing of scanned images to retrieve embedded data for inventory, ticketing, or authentication systems. Developers often need to configure DecodeType, iterate over results, and serialize output for downstream processing.
// Prompt: Read a supplied PNG file, set BarCodeReadType to DecodeType.Aztec, and save decoded CodeText values to JSON.
// Tags: aztec, barcode, decode, json, aspose.barcode, barcodereader, serialization

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading Aztec barcodes from an image file and exporting the decoded text to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional input and output file paths, reads Aztec barcodes, and writes results as JSON.
    /// </summary>
    /// <param name="args">Command‑line arguments: [0] input PNG path, [1] output JSON path.</param>
    static void Main(string[] args)
    {
        // Determine input and output file paths, using defaults if arguments are missing
        string inputPath = args.Length > 0 ? args[0] : "input.png";
        string outputPath = args.Length > 1 ? args[1] : "output.json";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Collect decoded barcode text values
        List<string> codeTexts = new List<string>();

        // Specify the barcode symbology to decode (Aztec)
        BaseDecodeType decodeType = DecodeType.Aztec;

        // Initialize the reader with the image file and the chosen decode type
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            // Iterate through all detected barcodes in the image
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Store non‑empty decoded text values
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    codeTexts.Add(result.CodeText);
                }
            }
        }

        // Serialize the list of decoded texts to a formatted JSON string
        string json = JsonSerializer.Serialize(codeTexts, new JsonSerializerOptions { WriteIndented = true });

        // Write the JSON output to the specified file
        File.WriteAllText(outputPath, json);

        // Inform the user about the operation result
        Console.WriteLine($"Decoded {codeTexts.Count} barcode(s). JSON saved to {outputPath}");
    }
}