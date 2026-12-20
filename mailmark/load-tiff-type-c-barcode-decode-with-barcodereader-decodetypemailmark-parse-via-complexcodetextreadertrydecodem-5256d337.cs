// Title: Decode Mailmark barcode from TIFF and export as JSON
// Description: Loads a TIFF image containing a Mailmark (Type C) barcode, decodes it using Aspose.BarCode, parses the complex codetext, and saves the result as a formatted JSON file.
// Category-Description: This example demonstrates Aspose.BarCode barcode recognition combined with the ComplexBarcode API to extract detailed information from Mailmark (postal) barcodes. It shows how to use BarCodeReader with DecodeType.Mailmark, parse the complex codetext via ComplexCodetextReader, and serialize the data to JSON—common tasks for mail processing, logistics, and document automation solutions. Developers looking for barcode decoding, complex codetext handling, and data export patterns will find this snippet useful.
// Prompt: Load TIFF Type C barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, and save JSON.
// Tags: mailmark, barcode, decoding, json, aspose.barcode, tiff, complexcodetextreader

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates loading a TIFF image containing a Mailmark barcode, decoding it,
/// parsing the complex codetext, and writing the extracted data to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs the barcode reading, decoding, and JSON export.
    /// </summary>
    static void Main()
    {
        // Define input TIFF file path and output JSON file path.
        string inputPath = "Mailmark4State.tif";
        string outputPath = "mailmark.json";

        // Verify that the input file exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize BarCodeReader to decode Mailmark barcodes from the TIFF image.
        using (var reader = new BarCodeReader(inputPath, DecodeType.Mailmark))
        {
            // Read all barcodes found in the image.
            var results = reader.ReadBarCodes();

            // Ensure at least one Mailmark barcode was detected.
            if (results.Length == 0)
            {
                Console.WriteLine("No Mailmark barcode detected.");
                return;
            }

            // Parse the complex codetext of the first detected Mailmark barcode.
            var mailmark = ComplexCodetextReader.TryDecodeMailmark(results[0].CodeText);
            if (mailmark == null)
            {
                Console.WriteLine("Failed to decode Mailmark codetext.");
                return;
            }

            // Serialize the decoded Mailmark object to a formatted JSON string.
            string json = JsonSerializer.Serialize(mailmark, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON output to the specified file.
            File.WriteAllText(outputPath, json);
            Console.WriteLine($"Decoded Mailmark data saved to {outputPath}");
        }
    }
}