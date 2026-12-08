// Title: Load and decode Mailmark Type L barcode, output JSON
// Description: Demonstrates generating a Mailmark Type L barcode, reading it with BarCodeReader using DecodeType.Mailmark, parsing the complex codetext, and saving the result as formatted JSON.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on complex barcode symbologies such as Mailmark. It showcases the use of ComplexBarcodeGenerator, BarCodeReader, and ComplexCodetextReader to create, decode, and interpret Mailmark data, a common requirement for postal and logistics applications. Developers looking for end‑to‑end handling of Mailmark codes can refer to this snippet for guidance.
// Prompt: Load PNG Type L barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, and save JSON.
// Tags: mailmark, barcode generation, barcode recognition, complex barcode, json, aspnet, aspose.barcode

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates a Mailmark Type L barcode, reads and decodes it,
/// then serializes the decoded data to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, reading, decoding, and JSON output.
    /// </summary>
    static void Main()
    {
        // Define file paths for the generated image and the resulting JSON.
        string imagePath = "MailmarkL.png";
        string jsonPath = "MailmarkL.json";

        // ------------------------------------------------------------
        // Generate a Mailmark Type L barcode using ComplexBarcodeGenerator.
        // ------------------------------------------------------------
        var mailmark = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Set the X-dimension (module size) to 4 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG image.
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Read and decode the generated Mailmark barcode.
        // ------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            // Attempt to read all barcodes from the image.
            var results = reader.ReadBarCodes();

            if (results.Length > 0)
            {
                // Try to parse the complex Mailmark codetext into a strongly‑typed object.
                var decoded = ComplexCodetextReader.TryDecodeMailmark(results[0].CodeText);

                if (decoded != null)
                {
                    // Serialize the decoded object to formatted JSON.
                    var json = JsonSerializer.Serialize(
                        decoded,
                        new JsonSerializerOptions { WriteIndented = true });

                    // Write the JSON to the specified file.
                    File.WriteAllText(jsonPath, json);
                    Console.WriteLine($"Decoded data saved to {jsonPath}");
                }
                else
                {
                    Console.WriteLine("Failed to decode Mailmark codetext.");
                }
            }
            else
            {
                Console.WriteLine("No barcode detected.");
            }
        }
    }
}