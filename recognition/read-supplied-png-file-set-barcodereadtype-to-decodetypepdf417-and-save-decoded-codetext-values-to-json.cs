// Title: Decode PDF417 barcodes from PNG and export to JSON
// Description: This example reads a PNG image, decodes all PDF417 barcodes using Aspose.BarCode, and writes the extracted CodeText values to a JSON file.
// Category-Description: Demonstrates barcode recognition with Aspose.BarCode's BarCodeReader, focusing on PDF417 decoding. Typical use cases include extracting data from scanned documents or forms and persisting results in JSON for further processing. Developers working with barcode scanning, data extraction, and file output will find this pattern useful.
// Prompt: Read a supplied PNG file, set BarCodeReadType to DecodeType.Pdf417, and save decoded CodeText values to JSON.
// Tags: pdf417, barcode decoding, json output, aspose.barcode, barcodereader, csharp

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading PDF417 barcodes from a PNG image and saving the decoded text to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional file path argument, decodes PDF417 barcodes, and writes results to output.json.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input PNG file path.</param>
    static void Main(string[] args)
    {
        // Determine input PNG file path (use first argument or default to "sample.png")
        string inputPath = args.Length > 0 ? args[0] : "sample.png";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Prepare a list to collect decoded CodeText values from each barcode
        List<string> decodedTexts = new List<string>();

        // Create a BarCodeReader configured to decode only PDF417 barcodes
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Pdf417))
        {
            // Read all barcodes present in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Extract the textual representation of each barcode and store it
            foreach (BarCodeResult result in results)
            {
                decodedTexts.Add(result.CodeText);
            }
        }

        // Serialize the list of decoded texts to a formatted JSON string
        string json = JsonSerializer.Serialize(decodedTexts, new JsonSerializerOptions { WriteIndented = true });

        // Build the output file path (same directory as input, named "output.json")
        string outputPath = Path.Combine(Path.GetDirectoryName(inputPath) ?? "", "output.json");

        // Write the JSON content to the output file
        File.WriteAllText(outputPath, json);

        // Inform the user of the operation result
        Console.WriteLine($"Decoded {decodedTexts.Count} barcode(s). JSON saved to: {outputPath}");
    }
}