// Title: Decode Swiss Post Domestic Mail barcode and export identifier to JSON
// Description: Demonstrates reading a Swiss Post domestic mail PNG image, decoding the barcode using Aspose.BarCode, and saving the extracted identifier to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of BarCodeReader with DecodeType.SwissPostParcel. Typical use cases include processing postal mail images to extract tracking or parcel identifiers and exporting results for downstream systems. Developers often need to read specific barcode symbologies, handle image files, and serialize data to common formats like JSON.
// Prompt: Read a Swiss Post Domestic Mail PNG, decode with DecodeType.SwissPostParcel, and output identifier to JSON file.
// Tags: barcode, swisspost, decoding, json, aspose.barcode, barcodereader, file-io

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates decoding a Swiss Post domestic mail barcode from an image and writing the identifier to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Reads the input PNG, decodes the barcode, and writes the result to output.json.
    /// </summary>
    static void Main()
    {
        // Build the full path to the input PNG file located in the current directory.
        string inputFile = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostDomesticMail.png");

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputFile))
        {
            Console.WriteLine($"Input file not found: {inputFile}");
            return;
        }

        // Variable to hold the decoded identifier from the barcode.
        string identifier = null;

        // Create a BarCodeReader configured to decode Swiss Post parcel barcodes.
        using (var reader = new BarCodeReader(inputFile, DecodeType.SwissPostParcel))
        {
            // Attempt to read all barcodes present in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Check if any barcodes were detected.
            if (results != null && results.Length > 0)
            {
                // Extract the text of the first detected barcode.
                identifier = results[0].CodeText;
                Console.WriteLine($"Decoded identifier: {identifier}");
            }
            else
            {
                Console.WriteLine("No barcode detected in the image.");
                return;
            }
        }

        // Create an anonymous object to hold the identifier for JSON serialization.
        var jsonObject = new { Identifier = identifier };

        // Serialize the object to a formatted JSON string.
        string json = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });

        // Determine the output file path in the current directory.
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "output.json");

        // Write the JSON string to the output file.
        File.WriteAllText(outputFile, json);
        Console.WriteLine($"Identifier written to JSON file: {outputFile}");
    }
}