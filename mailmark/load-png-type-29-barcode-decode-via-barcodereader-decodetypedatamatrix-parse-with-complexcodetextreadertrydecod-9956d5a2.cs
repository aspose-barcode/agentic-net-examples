// Title: Decode Mailmark2D Type_29 Barcode from PNG and Export to JSON
// Description: Loads a PNG image containing a Type_29 Mailmark2D barcode, decodes it using Aspose.BarCode's DataMatrix reader, extracts the Mailmark2D data, and writes the results to a formatted JSON file.
// Category-Description: This example demonstrates barcode recognition and complex barcode parsing with Aspose.BarCode for .NET. It showcases the use of BarCodeReader to detect DataMatrix symbols, ComplexCodetextReader to interpret Mailmark2D codetext, and serialization of the extracted data. Developers working with postal barcodes or custom 2‑D symbologies can use these APIs to automate data extraction and integration.
// Prompt: Load PNG Type_29 barcode, decode via BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, and save JSON.
// Tags: mailmark2d, datamatrix, barcode decoding, json output, aspose.barcode, complexbarcode, c#

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates loading a PNG image containing a Mailmark2D Type_29 barcode,
/// decoding it, and saving the extracted information as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional image path argument, processes the barcode,
    /// and writes the decoded data to "mailmark2d.json".
    /// </summary>
    static void Main(string[] args)
    {
        // Determine the image file path: use first argument or default file name.
        string imagePath = args.Length > 0 ? args[0] : "mailmark2d_type29.png";

        // Verify that the specified file exists before attempting to read.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for DataMatrix symbology.
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            // Read all barcodes found in the image.
            var results = reader.ReadBarCodes();

            // Collect successfully decoded Mailmark2D objects.
            var decodedList = new List<Mailmark2DCodetext>();

            foreach (var result in results)
            {
                // Try to parse the codetext as a Mailmark2D structure.
                var mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark != null)
                {
                    decodedList.Add(mailmark);
                }
            }

            // Serialize the list of Mailmark2D objects to formatted JSON.
            string json = JsonSerializer.Serialize(decodedList, new JsonSerializerOptions { WriteIndented = true });

            // Write the JSON output to a file.
            string jsonPath = "mailmark2d.json";
            File.WriteAllText(jsonPath, json);

            Console.WriteLine($"Decoded data saved to {jsonPath}");
        }
    }
}