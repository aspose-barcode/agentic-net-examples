// Title: Generate and decode a Mailmark Type L barcode saved as TIFF, then export JSON
// Description: This example creates a Mailmark Type L barcode, saves it as a TIFF image, reads and decodes it using Aspose.BarCode, parses the codetext, and writes the extracted data to a JSON file.
// Category-Description: Demonstrates Aspose.BarCode complex barcode generation and recognition for Mailmark symbology. It uses ComplexBarcodeGenerator, MailmarkCodetext, BarCodeReader, and ComplexCodetextReader to handle creation, decoding, and parsing of Mailmark barcodes—common tasks in postal and logistics applications where developers need to process Mailmark data and integrate it with other systems.
// Prompt: Load TIFF Type L barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, and save JSON.
// Tags: mailmark, barcode, tiff, json, generation, recognition, complexbarcode, aspnet, csharp

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a Mailmark Type L barcode, decoding it, and saving the parsed data as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, reads and decodes it, then writes the result to a JSON file.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary output directory for the generated files
        string outputDir = Path.Combine(Path.GetTempPath(), "MailmarkDemo");
        Directory.CreateDirectory(outputDir);

        // Define file paths for the TIFF image and the resulting JSON file
        string imagePath = Path.Combine(outputDir, "mailmark.tif");
        string jsonPath = Path.Combine(outputDir, "mailmark.json");

        // Create a Mailmark 4‑state Type L codetext instance with sample data
        var mailmark = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Generate the barcode image using ComplexBarcodeGenerator and save it as TIFF
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath, BarCodeImageFormat.Tiff);
        }

        // Verify that the TIFF image was successfully created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode from the TIFF file and decode it as a Mailmark symbology
        using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            var results = reader.ReadBarCodes();
            if (results.Length == 0)
            {
                Console.WriteLine("No Mailmark barcode detected.");
                return;
            }

            // Parse the decoded codetext into a strongly‑typed Mailmark object
            var decoded = ComplexCodetextReader.TryDecodeMailmark(results[0].CodeText);
            if (decoded == null)
            {
                Console.WriteLine("Failed to parse Mailmark codetext.");
                return;
            }

            // Serialize the parsed Mailmark data to a formatted JSON string
            string json = JsonSerializer.Serialize(decoded, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"Decoded Mailmark data saved to: {jsonPath}");
        }
    }
}