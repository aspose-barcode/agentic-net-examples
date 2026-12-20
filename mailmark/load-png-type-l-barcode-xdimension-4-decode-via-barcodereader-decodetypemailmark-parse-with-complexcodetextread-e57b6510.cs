// Title: Generate Mailmark Type L barcode, decode it, and export data to JSON
// Description: Demonstrates creating a Mailmark Type L barcode with a specific XDimension, reading it back using BarCodeReader, parsing the complex codetext, and saving the extracted information as a formatted JSON file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode operations category, showcasing the use of ComplexBarcodeGenerator for barcode creation, BarCodeReader with DecodeType.Mailmark for recognition, and ComplexCodetextReader for parsing. Developers working with postal barcodes such as Mailmark can learn how to generate, read, and process these symbols, a common requirement in logistics and mailing applications.
// Prompt: Load PNG Type L barcode XDimension 4, decode via BarCodeReader DecodeType.Mailmark, parse with ComplexCodetextReader.TryDecodeMailmark, and save JSON.
// Tags: mailmark, barcode, generation, recognition, json, complexbarcode, aspose.barcode

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Mailmark Type L barcode, decoding it, parsing the complex codetext,
/// and persisting the result as a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the full generate‑read‑parse‑save workflow.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary directory for the demo files.
        string tempDir = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define file paths for the generated PNG image and the resulting JSON output.
        string imagePath = Path.Combine(tempDir, "mailmark.png");
        string jsonPath = Path.Combine(tempDir, "mailmark.json");

        // Create a Mailmark codetext instance representing a 4‑state Type L barcode.
        MailmarkCodetext mailmark = new MailmarkCodetext
        {
            Format = 4,                     // Type L
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Generate the barcode image with an XDimension of 4 pixels.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was successfully created.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Initialize a reader configured to decode Mailmark barcodes.
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            // Attempt to read barcodes from the image.
            BarCodeResult[] results = reader.ReadBarCodes();
            if (results.Length == 0)
            {
                Console.WriteLine("No Mailmark barcode detected.");
                return;
            }

            // Extract the raw codetext from the first detected barcode.
            string codeText = results[0].CodeText;

            // Parse the complex Mailmark codetext into a strongly‑typed object.
            MailmarkCodetext decoded = ComplexCodetextReader.TryDecodeMailmark(codeText);
            if (decoded == null)
            {
                Console.WriteLine("Failed to parse Mailmark codetext.");
                return;
            }

            // Serialize the decoded object to a pretty‑printed JSON string.
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(decoded, options);

            // Write the JSON output to the designated file.
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"Decoded Mailmark data saved to: {jsonPath}");
        }
    }
}