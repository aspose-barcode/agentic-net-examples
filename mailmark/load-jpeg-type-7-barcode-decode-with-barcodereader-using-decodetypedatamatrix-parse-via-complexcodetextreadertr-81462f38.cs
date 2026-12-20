// Title: Generate Mailmark 2D Type_7 barcode, decode it, and export result as JSON
// Description: This example creates a Mailmark 2D Type_7 barcode image, reads it using BarCodeReader, parses the complex codetext, and saves the decoded data to a JSON file.
// Category-Description: Demonstrates Aspose.BarCode complex barcode generation and recognition, focusing on Mailmark 2D symbology. It showcases the use of ComplexBarcodeGenerator, BarCodeReader with DecodeType.DataMatrix, and ComplexCodetextReader for parsing. Ideal for developers needing to create, read, and process Mailmark barcodes in logistics or postal applications.
// Prompt: Load JPEG Type_7 barcode, decode with BarCodeReader using DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, and save JSON.
// Tags: barcode, datamatrix, mailmark, generation, decoding, json, aspose.barcode, complexbarcode

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of a Mailmark 2D Type_7 barcode, its decoding, and serialization of the decoded data to JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, reads and decodes it, then writes the result as JSON.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define paths for the generated image and the output JSON file
        string imagePath = Path.Combine(tempDir, "Mailmark2DType7.jpg");
        string jsonPath = Path.Combine(tempDir, "Mailmark2DResult.json");

        // Prepare Mailmark2D codetext with required fields
        var mailmark = new Mailmark2DCodetext
        {
            DataMatrixType = Mailmark2DType.Type_7,
            CustomerContent = "CUSTOM",
            VersionID = "1",
            InformationTypeID = "0",
            Class = "1",
            UPUCountryID = "44",
            SupplyChainID = 123456,
            ItemID = 789012,
            DestinationPostCodeAndDPS = "AB12CD3",
            RTSFlag = "0"
        };

        // Generate the Mailmark 2D barcode image and save it as JPEG
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4; // Set module size
            generator.Save(imagePath, BarCodeImageFormat.Jpeg);
        }

        // Verify that the image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create the barcode image.");
            return;
        }

        // Read and decode the barcode from the generated image
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                // Parse the complex codetext specific to Mailmark 2D
                Mailmark2DCodetext decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded == null)
                {
                    continue; // Skip if parsing failed
                }

                // Serialize the decoded object to formatted JSON
                string json = JsonSerializer.Serialize(decoded, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(jsonPath, json);
                Console.WriteLine($"Decoded data saved to: {jsonPath}");
            }
        }
    }
}