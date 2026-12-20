// Title: Decode Mailmark 4-State Barcode from PNG and Export JSON
// Description: Loads a PNG image containing a Mailmark Type‑C (4‑state) barcode, decodes it using BarCodeReader with DecodeType.Mailmark, parses the codetext into a MailmarkCodetext object, and writes the extracted fields to a JSON file.
// Category-Description: This example demonstrates Aspose.BarCode complex barcode operations, focusing on generation, recognition, and parsing of Mailmark barcodes. It showcases the use of ComplexBarcodeGenerator, BarCodeReader, and ComplexCodetextReader classes—common tools for developers handling postal and logistics barcodes. Typical scenarios include creating test barcodes, extracting structured data, and integrating barcode information into downstream systems such as JSON‑based APIs.
// Prompt: Load PNG Type C barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, and save JSON.
// Tags: mailmark, barcode, decode, json, aspose.barcode, complexbarcode, png

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates how to generate a Mailmark 4‑state barcode, read it from a PNG file,
/// decode the codetext, and serialize the extracted data to JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation (if needed), decoding,
    /// parsing, and JSON output.
    /// </summary>
    static void Main()
    {
        // Paths for the input PNG image and the output JSON file.
        string imagePath = "Mailmark4State.png";
        string jsonPath = "MailmarkData.json";

        // --------------------------------------------------------------------
        // Ensure a sample Mailmark 4‑state barcode image exists.
        // If the file is missing, generate it using ComplexBarcodeGenerator.
        // --------------------------------------------------------------------
        if (!File.Exists(imagePath))
        {
            // Create a MailmarkCodetext instance with required fields.
            MailmarkCodetext mailmark = new MailmarkCodetext
            {
                Format = 4,
                VersionID = 1,
                Class = "0",
                SupplychainID = 384224,
                ItemID = 16563762,
                DestinationPostCodePlusDPS = "EF61AH8T "
            };

            // Generate the barcode image and save it as PNG.
            using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // --------------------------------------------------------------------
        // Read and decode the Mailmark barcode from the PNG image.
        // --------------------------------------------------------------------
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            // Verify that at least one barcode was detected.
            if (results.Length == 0)
            {
                Console.WriteLine("No Mailmark barcode detected.");
                return;
            }

            // ----------------------------------------------------------------
            // Parse the raw codetext into a strongly‑typed MailmarkCodetext object.
            // ----------------------------------------------------------------
            MailmarkCodetext decoded = ComplexCodetextReader.TryDecodeMailmark(results[0].CodeText);
            if (decoded == null)
            {
                Console.WriteLine("Failed to parse Mailmark codetext.");
                return;
            }

            // ----------------------------------------------------------------
            // Serialize the decoded Mailmark data to a formatted JSON string.
            // ----------------------------------------------------------------
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(new
            {
                decoded.Format,
                decoded.VersionID,
                decoded.Class,
                decoded.SupplychainID,
                decoded.ItemID,
                decoded.DestinationPostCodePlusDPS
            }, options);

            // Write the JSON output to the specified file.
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"Decoded data saved to {jsonPath}");
        }
    }
}