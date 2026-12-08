// Title: Decode Mailmark BMP barcode and export data to JSON
// Description: Demonstrates loading a BMP Type C Mailmark barcode, decoding it with BarCodeReader, parsing the complex codetext, and saving the extracted fields as a formatted JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on Mailmark (Type C) barcode decoding. It showcases the use of BarCodeReader with DecodeType.Mailmark, ComplexCodetextReader for parsing, and System.Text.Json for output. Developers working with postal or logistics barcodes can reference this pattern for extracting structured data from Mailmark symbols.
// Prompt: Load BMP Type C barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, and save JSON.
// Tags: mailmark, barcode, decoding, json, aspnet, aspnet.barcode, complexcodetextreader, barcodereader

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates decoding a Mailmark barcode from a BMP image and saving the parsed data as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Reads the barcode, parses it, and writes JSON output.
    /// </summary>
    static void Main()
    {
        // Define input BMP image path and output JSON file path
        string imagePath = "mailmark.bmp";
        string jsonPath = "mailmark.json";

        // Verify that the input image file exists
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        try
        {
            // Initialize BarCodeReader for Mailmark decoding
            using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
            {
                // Read all detected barcodes from the image
                var results = reader.ReadBarCodes();

                // Ensure at least one Mailmark barcode was found
                if (results == null || results.Length == 0)
                {
                    Console.WriteLine("No Mailmark barcode detected.");
                    return;
                }

                // Process the first detected barcode
                var result = results[0];

                // Parse the complex Mailmark codetext into a strongly‑typed object
                var mailmark = ComplexCodetextReader.TryDecodeMailmark(result.CodeText);
                if (mailmark == null)
                {
                    Console.WriteLine("Failed to decode Mailmark codetext.");
                    return;
                }

                // Create an anonymous object with the fields of interest
                var jsonObject = new
                {
                    mailmark.Format,
                    mailmark.VersionID,
                    mailmark.Class,
                    mailmark.SupplychainID,
                    mailmark.ItemID,
                    mailmark.DestinationPostCodePlusDPS
                };

                // Serialize the object to formatted JSON
                string json = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });

                // Write the JSON output to the specified file
                File.WriteAllText(jsonPath, json);
                Console.WriteLine($"Decoded data saved to {jsonPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any unexpected errors
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}