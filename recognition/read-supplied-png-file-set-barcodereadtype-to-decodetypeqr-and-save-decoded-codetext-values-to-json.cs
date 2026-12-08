// Title: Decode QR Code from PNG and export results to JSON
// Description: This example reads a PNG image, extracts QR code text using Aspose.BarCode, and writes the decoded strings to a JSON file.
// Category-Description: Demonstrates barcode recognition with Aspose.BarCode's BarCodeReader, focusing on QR code decoding. Typical use cases include batch processing of images to retrieve embedded data for inventory, ticketing, or authentication systems. Developers often need to read multiple barcodes, filter results, and serialize them for downstream processing.
// Prompt: Read a supplied PNG file, set BarCodeReadType to DecodeType.QR, and save decoded CodeText values to JSON.
// Tags: qr, barcode, decoding, json, aspose.barcode, barcodereader, serialization

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that reads a PNG image, decodes QR barcodes, and saves the extracted text to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional file path argument, processes the image, and writes results.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input PNG path.</param>
    static void Main(string[] args)
    {
        // Resolve the input file path: use first argument if provided, otherwise default to "input.png"
        string inputPath = args.Length > 0 ? args[0] : "input.png";

        // Verify that the file exists before attempting to read it
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Collection to hold decoded barcode text values
        List<string> codeTexts = new List<string>();

        // Specify that only QR codes should be decoded
        BaseDecodeType decodeType = DecodeType.QR;

        // Initialize the barcode reader with the image file and the desired decode type
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            // Iterate through all detected barcodes in the image
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Add non‑empty CodeText values to the result list
                if (!string.IsNullOrEmpty(result.CodeText))
                {
                    codeTexts.Add(result.CodeText);
                }
            }
        }

        // Build the output JSON file path in the same directory as the input image
        string outputPath = Path.Combine(Path.GetDirectoryName(inputPath) ?? "", "decoded.json");

        // Serialize the list of decoded texts to a formatted JSON string
        string json = JsonSerializer.Serialize(codeTexts, new JsonSerializerOptions { WriteIndented = true });

        // Write the JSON content to the output file
        File.WriteAllText(outputPath, json);

        // Inform the user where the results were saved
        Console.WriteLine($"Decoded CodeText values saved to: {outputPath}");
    }
}