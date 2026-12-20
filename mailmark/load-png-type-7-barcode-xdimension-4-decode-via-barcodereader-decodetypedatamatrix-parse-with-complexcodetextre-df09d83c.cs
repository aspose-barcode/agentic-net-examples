// Title: Generate and Decode Mailmark 2D Type 7 Barcode to JSON
// Description: This example creates a Mailmark 2D Type 7 barcode, decodes it, extracts its fields, and writes the data to a JSON file.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition of complex 2D barcodes. It uses ComplexBarcodeGenerator to create a Mailmark2D barcode, BarCodeReader with DecodeType.DataMatrix to read it, and ComplexCodetextReader to parse the Mailmark payload. Ideal for developers needing to automate barcode creation, extraction, and serialization in logistics or postal applications.
// Prompt: Load PNG Type_7 barcode (XDimension 4), decode via BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, and save JSON.
// Tags: mailmark,2d barcode,generation,recognition,json,aspose.barcode,complexbarcode

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a Mailmark 2D Type 7 barcode, decoding it, and saving the extracted data as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, reads and parses it, then writes the result to a JSON file.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare temporary working directory and file paths
        // --------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string imagePath = Path.Combine(tempDir, "Mailmark2D_Type7.png");
        string jsonPath = Path.Combine(tempDir, "Mailmark2D_Result.json");

        // --------------------------------------------------------------------
        // Generate a Mailmark 2D Type 7 barcode with XDimension = 4 pixels
        // --------------------------------------------------------------------
        var mailmark2D = new Mailmark2DCodetext
        {
            DataMatrixType = Mailmark2DType.Type_7,
            CustomerContent = "CUST01"
        };
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Verify that the barcode image was successfully created
        // --------------------------------------------------------------------
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Decode the barcode using DataMatrix decoder and parse Mailmark fields
        // --------------------------------------------------------------------
        var results = new List<Dictionary<string, object>>();
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                var mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark == null)
                    continue;

                var dict = new Dictionary<string, object>
                {
                    { "UPUCountryID", mailmark.UPUCountryID },
                    { "InformationTypeID", mailmark.InformationTypeID },
                    { "VersionID", mailmark.VersionID },
                    { "Class", mailmark.Class },
                    { "SupplyChainID", mailmark.SupplyChainID },
                    { "ItemID", mailmark.ItemID },
                    { "DestinationPostCodeAndDPS", mailmark.DestinationPostCodeAndDPS },
                    { "RTSFlag", mailmark.RTSFlag },
                    { "ReturnToSenderPostCode", mailmark.ReturnToSenderPostCode },
                    { "CustomerContent", mailmark.CustomerContent }
                };
                results.Add(dict);
            }
        }

        // --------------------------------------------------------------------
        // Serialize the extracted data to a formatted JSON file
        // --------------------------------------------------------------------
        string json = JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(jsonPath, json);

        // --------------------------------------------------------------------
        // Output locations of generated files
        // --------------------------------------------------------------------
        Console.WriteLine($"Barcode image saved to: {imagePath}");
        Console.WriteLine($"Decoded data saved to JSON: {jsonPath}");
    }
}