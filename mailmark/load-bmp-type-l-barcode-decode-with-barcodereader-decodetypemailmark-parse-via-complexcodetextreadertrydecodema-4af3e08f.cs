// Title: Decode BMP Type L Mailmark barcode and export data to JSON
// Description: Demonstrates generating a Mailmark Type L barcode as a BMP image, reading it with BarCodeReader, parsing the codetext, and saving the extracted information as a formatted JSON file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on complex barcode types such as Mailmark. It showcases the use of ComplexBarcodeGenerator, BarCodeReader with DecodeType.Mailmark, and ComplexCodetextReader to handle Mailmark data, a common requirement for logistics and postal applications where developers need to create, read, and process Mailmark symbols programmatically.
// Prompt: Load BMP Type L barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, and save JSON.
// Tags: mailmark, barcode, bmp, json, generation, recognition, complexbarcode, aspnet, csharp

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Demonstrates creating a Mailmark Type L barcode, decoding it, and persisting the decoded data as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a BMP barcode, reads and decodes it, then writes the result to a JSON file.
    /// </summary>
    static void Main()
    {
        // Create a temporary working directory to store generated files
        string workDir = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for the barcode image and the JSON output
        string imagePath = Path.Combine(workDir, "MailmarkTypeL.bmp");
        string jsonPath = Path.Combine(workDir, "MailmarkData.json");

        // Configure Mailmark codetext for a 4‑state Type L barcode
        MailmarkCodetext mailmark = new MailmarkCodetext
        {
            Format = 4,                 // 4‑state format
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Generate the barcode image using ComplexBarcodeGenerator
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4; // Set module size
            generator.Save(imagePath, BarCodeImageFormat.Bmp);
        }

        // Verify that the image file was successfully created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // Initialize BarCodeReader to decode Mailmark barcodes from the image
        using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            var results = reader.ReadBarCodes();

            // Ensure at least one barcode was detected
            if (results.Length == 0)
            {
                Console.WriteLine("No Mailmark barcode detected in the image.");
                return;
            }

            // Extract the raw codetext from the first detected barcode
            string codeText = results[0].CodeText;

            // Parse the Mailmark codetext into a strongly‑typed object
            MailmarkCodetext decoded = ComplexCodetextReader.TryDecodeMailmark(codeText);
            if (decoded == null)
            {
                Console.WriteLine("Failed to parse the Mailmark codetext.");
                return;
            }

            // Serialize the decoded Mailmark data to a formatted JSON string
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(decoded, options);

            // Write the JSON output to the designated file
            File.WriteAllText(jsonPath, json);

            // Inform the user of the locations of the generated files
            Console.WriteLine($"Barcode image saved to: {imagePath}");
            Console.WriteLine($"Decoded data saved to JSON: {jsonPath}");
        }
    }
}