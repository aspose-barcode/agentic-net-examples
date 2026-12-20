// Title: Generate, Decode, and Export Mailmark 2D Type_7 Barcode to JSON
// Description: This example creates a Mailmark 2D Type_7 barcode with custom content, reads it using the DataMatrix decoder, extracts the complex Mailmark fields, and writes the result to a JSON file.
// Category-Description: Demonstrates Aspose.BarCode generation, recognition, and complex barcode parsing for postal Mailmark 2D symbology. It showcases the use of ComplexBarcodeGenerator, BarCodeReader (DecodeType.DataMatrix), and ComplexCodetextReader to handle Mailmark 2D Type_7 codes—common in logistics for tracking and routing. Ideal for developers needing end‑to‑end barcode workflows, from image creation to structured data export.
// Prompt: Load PNG Type_7 barcode with CustomerContent, decode using BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, and save JSON.
// Tags: barcode, datamatrix, mailmark, json, generation, recognition, complexbarcode, aspnet

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Represents the deserialized result of a Mailmark 2D barcode.
/// </summary>
class Mailmark2DResult
{
    public string UPUCountryID { get; set; }
    public string InformationTypeID { get; set; }
    public string VersionID { get; set; }
    public string Class { get; set; }
    public int SupplyChainID { get; set; }
    public int ItemID { get; set; }
    public string DestinationPostCodeAndDPS { get; set; }
    public string RTSFlag { get; set; }
    public string ReturnToSenderPostCode { get; set; }
    public string CustomerContent { get; set; }
}

/// <summary>
/// Demonstrates generating a Mailmark 2D Type_7 barcode, decoding it, and saving the parsed data as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, reads and parses it, then writes the result to a JSON file.
    /// </summary>
    static void Main()
    {
        // Prepare output directory and file paths
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);
        string imagePath = Path.Combine(outputDir, "Mailmark2DType7.png");
        string jsonPath = Path.Combine(outputDir, "Mailmark2DResult.json");

        // ------------------------------------------------------------
        // Generate a Mailmark 2D Type_7 barcode with custom customer content
        // ------------------------------------------------------------
        var mailmark2D = new Mailmark2DCodetext
        {
            DataMatrixType = Mailmark2DType.Type_7,
            CustomerContent = "CUSTOM"
        };

        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            // Set image resolution (pixel size of a single module)
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            // Save the generated barcode as PNG
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Decode the barcode image and parse the complex Mailmark codetext
        // ------------------------------------------------------------
        Mailmark2DCodetext decoded = null;
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                // Attempt to decode Mailmark 2D specific fields
                decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded != null)
                {
                    break; // Stop after the first successful decode
                }
            }
        }

        // ------------------------------------------------------------
        // If decoding succeeded, map to a plain object and serialize to JSON
        // ------------------------------------------------------------
        if (decoded != null)
        {
            var resultObject = new Mailmark2DResult
            {
                UPUCountryID = decoded.UPUCountryID,
                InformationTypeID = decoded.InformationTypeID,
                VersionID = decoded.VersionID,
                Class = decoded.Class,
                SupplyChainID = decoded.SupplyChainID,
                ItemID = decoded.ItemID,
                DestinationPostCodeAndDPS = decoded.DestinationPostCodeAndDPS,
                RTSFlag = decoded.RTSFlag,
                ReturnToSenderPostCode = decoded.ReturnToSenderPostCode,
                CustomerContent = decoded.CustomerContent
            };

            // Serialize with indentation for readability
            string json = JsonSerializer.Serialize(resultObject, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"Decoded data saved to JSON: {jsonPath}");
        }
        else
        {
            Console.WriteLine("Failed to decode Mailmark 2D barcode.");
        }
    }
}