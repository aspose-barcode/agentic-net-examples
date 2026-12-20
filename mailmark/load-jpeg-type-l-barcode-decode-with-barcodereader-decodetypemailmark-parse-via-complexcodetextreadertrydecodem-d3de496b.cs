// Title: Decode Mailmark barcode from JPEG and export data as JSON
// Description: Demonstrates loading a JPEG image containing a Type L Mailmark barcode, decoding it using Aspose.BarCode's Mailmark reader, parsing the complex codetext, and saving the extracted information to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on Mailmark (postal) symbology. It showcases the BarCodeReader with DecodeType.Mailmark, the ComplexCodetextReader for parsing complex codetext, and System.Text.Json for serialization. Developers working with postal barcodes often need to extract structured data for downstream processing or integration with logistics systems.
// Prompt: Load JPEG Type L barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, and save JSON.
// Tags: mailmark, barcode, decoding, json, serialization, aspose.barcode, complexcodetextreader

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates decoding a Mailmark barcode from a JPEG image and saving the parsed data as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Reads the image, decodes the Mailmark barcode, parses its data, and writes it to a JSON file.
    /// </summary>
    static void Main()
    {
        // Define input JPEG image path and output JSON file path.
        string imagePath = "Mailmark4State.jpg";
        string jsonPath = "MailmarkData.json";

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize BarCodeReader for Mailmark decoding.
        using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            // Attempt to read barcodes from the image.
            var results = reader.ReadBarCodes();

            // Check if any Mailmark barcode was detected.
            if (results == null || results.Length == 0)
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

            // Serialize the parsed Mailmark data to formatted JSON.
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(mailmark, options);

            // Write the JSON output to the specified file.
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"Mailmark data saved to {jsonPath}");
        }
    }
}