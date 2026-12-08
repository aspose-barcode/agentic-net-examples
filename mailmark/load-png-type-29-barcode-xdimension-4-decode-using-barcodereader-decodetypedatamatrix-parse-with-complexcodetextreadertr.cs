// Title: Decode Mailmark2D Type_29 barcode and extract CustomerContent
// Description: Loads a PNG image of a Mailmark2D Type_29 barcode, decodes it using the DataMatrix reader, parses the complex codetext, extracts the CustomerContent field, and writes it to a text file.
// Category-Description: This example demonstrates Aspose.BarCode generation and recognition of complex 2‑D barcodes (Mailmark2D). It showcases the use of ComplexBarcodeGenerator for creating a barcode, BarCodeReader with DecodeType.DataMatrix for reading, and ComplexCodetextReader for parsing the codetext. Developers working with postal or logistics solutions often need to generate Mailmark2D symbols, decode them, and retrieve embedded data such as customer identifiers.
// Prompt: Load PNG Type_29 barcode XDimension 4, decode using BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: mailmark2d, datamatrix, barcode decoding, complexcodetext, aspnet bar code, file output

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating (if needed), reading, and decoding a Mailmark2D Type_29 barcode,
/// then extracting the CustomerContent field and saving it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Handles image preparation, barcode decoding, and output writing.
    /// </summary>
    static void Main()
    {
        string imagePath = "mailmark2d_type29.png";
        string outputPath = "CustomerContent.txt";

        // ------------------------------------------------------------
        // Ensure the barcode image exists; generate it if missing.
        // ------------------------------------------------------------
        if (!File.Exists(imagePath))
        {
            // Create Mailmark2D codetext with required fields.
            var mailmark2D = new Mailmark2DCodetext
            {
                InformationTypeID = "0",
                VersionID = "1",
                Class = "1",
                RTSFlag = "0",
                SupplyChainID = 384224,
                ItemID = 16563762,
                DestinationPostCodeAndDPS = "EF61AH8T ",
                CustomerContent = "CUST01",
                CustomerContentEncodeMode = DataMatrixEncodeMode.C40,
                DataMatrixType = Mailmark2DType.Type_29
            };

            // Generate the barcode image with XDimension set to 4 pixels.
            using (var generator = new ComplexBarcodeGenerator(mailmark2D))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4f;
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // ------------------------------------------------------------
        // Read and decode the barcode from the PNG file.
        // ------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                // Parse the complex codetext to obtain a Mailmark2D object.
                var decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded != null && !string.IsNullOrEmpty(decoded.CustomerContent))
                {
                    // Write the extracted CustomerContent to a text file.
                    File.WriteAllText(outputPath, decoded.CustomerContent);
                    Console.WriteLine($"CustomerContent extracted and saved to '{outputPath}'.");
                }
                else
                {
                    Console.WriteLine("Failed to decode Mailmark2D or CustomerContent is empty.");
                }
            }
        }
    }
}