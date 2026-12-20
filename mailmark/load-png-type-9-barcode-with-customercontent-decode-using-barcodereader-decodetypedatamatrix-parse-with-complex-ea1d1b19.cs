// Title: Generate and Decode Mailmark 2D Type 9 Barcode, then Export to JSON
// Description: Creates a Mailmark 2D Type 9 barcode with custom customer content, reads it back, parses the Mailmark fields, and writes the extracted data to a JSON file.
// Category-Description: Demonstrates Aspose.BarCode complex barcode generation and recognition for Mailmark 2D symbology. Shows how to use ComplexBarcodeGenerator, BarCodeReader with DecodeType.DataMatrix, and ComplexCodetextReader to decode Mailmark data, a common task for logistics and postal applications. Ideal for developers needing to create, read, and process Mailmark barcodes in .NET.
// Prompt: Load PNG Type_9 barcode with CustomerContent, decode using BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, and save JSON.
// Tags: datamatrix, mailmark, complexbarcode, generation, recognition, json, aspose.barcode

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Mailmark 2D Type 9 barcode, decodes it,
/// extracts the structured data, and saves the result as a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // 1. Prepare a temporary working folder for the generated files.
        // --------------------------------------------------------------------
        string workFolder = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Paths for the barcode image and the JSON output.
        string imagePath = Path.Combine(workFolder, "Mailmark2D_Type9.png");
        string jsonPath = Path.Combine(workFolder, "Mailmark2D.json");

        // --------------------------------------------------------------------
        // 2. Build the Mailmark 2D codetext (Type 9) with required fields.
        // --------------------------------------------------------------------
        var mailmark2D = new Mailmark2DCodetext
        {
            InformationTypeID = "0",
            VersionID = "1",
            Class = "0",
            RTSFlag = "0",
            SupplyChainID = 384224,
            ItemID = 16563762,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            CustomerContent = "CUST01",
            DataMatrixType = Mailmark2DType.Type_9
        };

        // --------------------------------------------------------------------
        // 3. Generate the barcode image using ComplexBarcodeGenerator.
        // --------------------------------------------------------------------
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4; // Set module size.
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // 4. Read and decode the barcode from the generated PNG.
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                // Attempt to parse the Mailmark 2D codetext.
                var decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded == null)
                {
                    continue; // Skip if parsing failed.
                }

                // ----------------------------------------------------------------
                // 5. Map the decoded fields to an anonymous object for JSON output.
                // ----------------------------------------------------------------
                var data = new
                {
                    decoded.UPUCountryID,
                    decoded.InformationTypeID,
                    decoded.VersionID,
                    decoded.Class,
                    decoded.SupplyChainID,
                    decoded.ItemID,
                    decoded.DestinationPostCodeAndDPS,
                    decoded.RTSFlag,
                    decoded.ReturnToSenderPostCode,
                    decoded.CustomerContent
                };

                // Serialize the data to formatted JSON.
                string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(jsonPath, json);
                Console.WriteLine($"Decoded data saved to JSON: {jsonPath}");
            }
        }
    }
}