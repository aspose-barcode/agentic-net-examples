// Title: Decode Mailmark 2D Type_7 barcode from BMP and export to JSON
// Description: Loads a BMP image containing a Type_7 Mailmark 2D barcode, decodes it using Aspose.BarCode's BarCodeReader, parses the complex codetext, and saves the extracted data as a formatted JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition and complex barcode processing category. It demonstrates using BarCodeReader with DecodeType.DataMatrix and ComplexCodetextReader to handle Mailmark 2D symbology, a common requirement for postal automation and logistics applications. Developers often need to extract structured information from Mailmark barcodes and serialize it for downstream systems.
// Prompt: Load BMP Type_7 barcode, decode with BarCodeReader using DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, and save JSON.
// Tags: barcode, datamatrix, mailmark, json, aspose.barcode, complexbarcode, decoding

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates loading a BMP image with a Mailmark 2D Type_7 barcode,
/// decoding it, extracting structured data, and saving the result as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs image validation, barcode decoding,
    /// Mailmark parsing, and JSON serialization.
    /// </summary>
    static void Main()
    {
        // Path to the BMP image containing the Mailmark 2D Type_7 barcode.
        string imagePath = "mailmark2d_type7.bmp";

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Collection to hold successfully decoded Mailmark objects.
        var decodedList = new List<Mailmark2DCodetext>();

        // Initialize the barcode reader for DataMatrix symbology.
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            // Iterate through all detected barcodes in the image.
            foreach (var result in reader.ReadBarCodes())
            {
                // Attempt to parse the complex codetext as a Mailmark 2D structure.
                var mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark != null)
                {
                    // Add the parsed Mailmark data to the result list.
                    decodedList.Add(mailmark);
                }
            }
        }

        // Serialize the list of Mailmark objects to a pretty‑printed JSON string.
        string json = JsonSerializer.Serialize(decodedList, new JsonSerializerOptions { WriteIndented = true });

        // Write the JSON output to a file in the same directory.
        string jsonPath = "mailmark2d_result.json";
        File.WriteAllText(jsonPath, json);

        Console.WriteLine($"Decoded data saved to {jsonPath}");
    }
}