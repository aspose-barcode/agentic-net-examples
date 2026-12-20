// Title: Decode Mailmark2D Type_29 Barcode from PNG and Save as JSON
// Description: Loads a PNG image containing a Mailmark2D Type_29 barcode, decodes it using Aspose.BarCode's DataMatrix reader, parses the codetext with ComplexCodetextReader, and writes the extracted data to a JSON file.
// Category-Description: This example demonstrates Aspose.BarCode barcode recognition and complex codetext parsing for Mailmark2D symbology. It shows how to generate a sample barcode, configure XDimension, read DataMatrix barcodes with BarCodeReader, decode Mailmark2D using ComplexCodetextReader, and serialize the result to JSON. Developers working with postal barcodes, DataMatrix, or complex barcode formats can use these APIs for automated scanning and data extraction.
// Prompt: Load PNG Type_29 barcode XDimension 4, decode using BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, and save JSON.
// Tags: mailmark2d, datamatrix, barcode decoding, json, aspose.barcode, complexbarcode, codetext parsing

using System;
using System.IO;
using System.Text.Json;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an example of decoding a Mailmark2D Type_29 barcode from an image and saving the parsed data as JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates a sample barcode if needed, reads the barcode, parses the codetext, and writes the result to a JSON file.
    /// </summary>
    static void Main()
    {
        string imagePath = "Mailmark2D_Type29.png";
        string jsonPath = "Mailmark2D_Result.json";

        // Ensure the barcode image exists; generate a sample if missing
        if (!File.Exists(imagePath))
        {
            // Create a Mailmark2D codetext with Type_29 and sample customer content
            var mailmark2D = new Mailmark2DCodetext
            {
                DataMatrixType = Mailmark2DType.Type_29,
                CustomerContent = "CUST01"
            };

            // Generate the barcode image with XDimension set to 4 pixels
            using (var generator = new ComplexBarcodeGenerator(mailmark2D))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4f;
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Decode the barcode using DataMatrix decode type
        BaseDecodeType decodeType = DecodeType.DataMatrix;
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            // Iterate through all detected barcodes in the image
            foreach (var result in reader.ReadBarCodes())
            {
                // Attempt to parse the Mailmark2D codetext
                var decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded != null)
                {
                    // Serialize the decoded object to formatted JSON
                    string json = JsonSerializer.Serialize(decoded, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(jsonPath, json);
                    Console.WriteLine($"Decoded data saved to {jsonPath}");
                }
                else
                {
                    Console.WriteLine("Failed to decode Mailmark2D codetext.");
                }
            }
        }
    }
}