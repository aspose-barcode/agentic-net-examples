// Title: Decode Mailmark2D Type_9 barcode from JPEG and export as JSON
// Description: Loads a JPEG image containing a Mailmark2D Type 9 barcode, decodes it using Aspose.BarCode's DataMatrix reader, parses the complex codetext, and saves the extracted data as a formatted JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading and complex barcode parsing category. It demonstrates using BarCodeReader with DecodeType.DataMatrix, ComplexCodetextReader, and Mailmark2DCodetext to extract structured information from Mailmark2D symbols. Developers commonly use these APIs to read postal barcodes, validate data, and integrate barcode data into business workflows.
// Prompt: Load JPEG Type_9 barcode, decode with BarCodeReader DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, and save JSON.
// Tags: barcode, datamatrix, mailmark2d, json, aspose.barcode, decoding, complexcodetext, csharp

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates loading a JPEG image containing a Mailmark2D Type_9 barcode,
/// decoding it, parsing the complex codetext, and saving the result as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Accepts an optional file path argument,
    /// decodes the barcode, and writes the parsed data to a JSON file.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument can specify the input image path.</param>
    static void Main(string[] args)
    {
        // Determine the input image path, defaulting to "Mailmark2DType9.jpg"
        string inputPath = "Mailmark2DType9.jpg";
        if (args.Length > 0)
        {
            inputPath = args[0];
        }

        // Verify that the specified file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Initialize the barcode reader for DataMatrix symbology on the given image
        using (var reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
        {
            // Attempt to read all barcodes present in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Ensure at least one barcode was detected
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Use the first detected barcode result
            BarCodeResult result = results[0];

            // Parse the Mailmark2D codetext using the complex codetext reader
            Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
            if (mailmark == null)
            {
                Console.WriteLine("Failed to parse Mailmark2D codetext.");
                return;
            }

            // Serialize the parsed Mailmark2D object to formatted JSON
            string json = JsonSerializer.Serialize(mailmark, new JsonSerializerOptions { WriteIndented = true });

            // Determine the output JSON file path by changing the input file's extension
            string outputPath = Path.ChangeExtension(inputPath, ".json");

            // Write the JSON content to the output file
            File.WriteAllText(outputPath, json);
            Console.WriteLine($"JSON saved to {outputPath}");
        }
    }
}