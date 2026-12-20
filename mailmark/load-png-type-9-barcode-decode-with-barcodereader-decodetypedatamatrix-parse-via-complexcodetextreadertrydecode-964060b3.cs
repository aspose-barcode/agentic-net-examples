// Title: Decode Mailmark2D Type_9 barcode from PNG and export result as JSON
// Description: Demonstrates loading a PNG image containing a Mailmark2D Type_9 DataMatrix barcode, decoding it with BarCodeReader, parsing the complex codetext, and saving the extracted information to a JSON file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode processing category, showcasing the use of ComplexBarcodeGenerator, BarCodeReader with DecodeType.DataMatrix, and ComplexCodetextReader for Mailmark2D symbology. Developers working with postal barcodes can learn how to generate, read, and interpret Mailmark2D codes, a common requirement for logistics and mailing applications.
// Prompt: Load PNG Type_9 barcode, decode with BarCodeReader DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, and save JSON.
// Tags: datamatrix, mailmark2d, barcode generation, barcode reading, json serialization, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a Mailmark2D Type_9 barcode, decoding it, and saving the parsed data as JSON.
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
        string imagePath = Path.Combine(tempDir, "Mailmark2D_Type9.png");
        string jsonPath = Path.Combine(tempDir, "Mailmark2D_Result.json");

        // --------------------------------------------------------------------
        // Create Mailmark2D codetext with required fields
        // --------------------------------------------------------------------
        var mailmark2d = new Mailmark2DCodetext
        {
            InformationTypeID = "0",
            VersionID = "1",
            Class = "0",
            RTSFlag = "0",
            SupplyChainID = 384224,
            ItemID = 1,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            CustomerContent = "CUST01",
            CustomerContentEncodeMode = DataMatrixEncodeMode.C40,
            DataMatrixType = Mailmark2DType.Type_9
        };

        // --------------------------------------------------------------------
        // Generate the barcode image and save it as PNG
        // --------------------------------------------------------------------
        using (var generator = new ComplexBarcodeGenerator(mailmark2d))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Read and decode the barcode from the generated image
        // --------------------------------------------------------------------
        var decodedList = new List<Mailmark2DCodetext>();
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Parse the complex codetext specific to Mailmark2D
                Mailmark2DCodetext decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded != null)
                {
                    decodedList.Add(decoded);
                }
            }
        }

        // --------------------------------------------------------------------
        // Serialize the decoded results to a formatted JSON file
        // --------------------------------------------------------------------
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(decodedList, jsonOptions);
        File.WriteAllText(jsonPath, json);

        // --------------------------------------------------------------------
        // Output the locations of the generated files
        // --------------------------------------------------------------------
        Console.WriteLine("Barcode image saved to: " + imagePath);
        Console.WriteLine("Decoded JSON saved to: " + jsonPath);
    }
}