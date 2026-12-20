// Title: Generate, read, and export Mailmark 4‑State barcode as JSON
// Description: This example creates a Mailmark 4‑State barcode, saves it as a JPEG, decodes it using BarCodeReader with DecodeType.Mailmark, parses the codetext, and writes the result to a JSON file.
// Category-Description: Demonstrates Aspose.BarCode complex barcode generation and recognition. It showcases the use of ComplexBarcodeGenerator to create postal Mailmark symbols, BarCodeReader to detect and read them, and ComplexCodetextReader to parse the structured codetext. Typical scenarios include automating mail processing, validating postal data, and integrating barcode data into downstream systems. Developers working with Aspose.BarCode often need examples that cover end‑to‑end workflows from image creation to data extraction and serialization.
// Prompt: Load JPEG Type C barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, and save JSON.
// Tags: mailmark, barcode generation, barcode reading, json, complexbarcode, aspose.barcode

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Mailmark 4‑State barcode, decoding it, and saving the parsed data as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a temporary working folder, generates a Mailmark barcode image,
    /// reads and decodes it, and writes the decoded information to a JSON file.
    /// </summary>
    static void Main()
    {
        // Prepare a unique working folder in the system temp directory
        string workFolder = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Define file paths for the generated JPEG image and the JSON output
        string imagePath = Path.Combine(workFolder, "Mailmark4State.jpg");
        string jsonPath = Path.Combine(workFolder, "MailmarkData.json");

        // Create Mailmark 4‑State codetext with required fields
        MailmarkCodetext mailmarkCode = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Generate the barcode image using ComplexBarcodeGenerator
        using (var generator = new ComplexBarcodeGenerator(mailmarkCode))
        {
            // Set the X‑dimension (module size) in pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            // Save the generated barcode as a JPEG file
            generator.Save(imagePath, BarCodeImageFormat.Jpeg);
        }

        // Variable to hold the decoded Mailmark data
        MailmarkCodetext decoded = null;

        // Read and decode the barcode from the saved image
        using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            // Retrieve all detected barcodes (should be one in this case)
            var results = reader.ReadBarCodes();
            if (results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText))
            {
                // Parse the raw codetext into a structured MailmarkCodetext object
                decoded = ComplexCodetextReader.TryDecodeMailmark(results[0].CodeText);
            }
        }

        // Serialize the decoded data to a formatted JSON file if decoding succeeded
        if (decoded != null)
        {
            string json = JsonSerializer.Serialize(decoded, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"Decoded Mailmark data saved to: {jsonPath}");
        }
        else
        {
            Console.WriteLine("No Mailmark barcode detected or decoding failed.");
        }
    }
}