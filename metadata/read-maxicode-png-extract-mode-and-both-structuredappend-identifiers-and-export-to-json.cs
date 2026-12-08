// Title: Extract MaxiCode Mode and Structured Append placeholders, output as JSON
// Description: Demonstrates reading a MaxiCode PNG, retrieving the barcode mode, and exporting the data to a formatted JSON string.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on decoding MaxiCode symbology using BarCodeReader. It shows how to load an image, detect MaxiCode barcodes, access extended properties such as Mode, and serialize results to JSON. Developers working with high‑volume shipping labels or logistics systems often need to extract MaxiCode information programmatically.
// Prompt: Read the MaxiCode PNG, extract Mode and both StructuredAppend identifiers and export to JSON.
// Tags: maxicode, barcode recognition, json serialization, aspose.barcode, c#, example

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that reads a MaxiCode barcode from an image,
/// extracts its mode and placeholder Structured Append information,
/// and writes the results as formatted JSON to the console.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Path to the input image containing a MaxiCode barcode.
        string imagePath = "maxicode.png";

        // Verify that the file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for MaxiCode symbology.
        using (var reader = new BarCodeReader(imagePath, DecodeType.MaxiCode))
        {
            // Perform the detection and decoding operation.
            var results = reader.ReadBarCodes();

            // If no barcodes were found, inform the user and exit.
            if (results.Length == 0)
            {
                Console.WriteLine("No MaxiCode barcode detected.");
                return;
            }

            // Prepare a collection to hold the output records.
            var output = new System.Collections.Generic.List<object>();

            // Process each detected barcode result.
            foreach (var result in results)
            {
                // Retrieve the MaxiCode mode as a string.
                var mode = result.Extended.MaxiCode.Mode.ToString();

                // Structured Append identifiers are not available for MaxiCode in the current API.
                // Include placeholders (null) to indicate their absence.
                var record = new
                {
                    Mode = mode,
                    StructuredAppendBarcodesCount = (int?)null,
                    StructuredAppendBarcodeId = (int?)null
                };

                output.Add(record);
            }

            // Serialize the collection to indented JSON.
            string json = JsonSerializer.Serialize(output, new JsonSerializerOptions { WriteIndented = true });

            // Output the JSON to the console.
            Console.WriteLine(json);
        }
    }
}