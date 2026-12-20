// Title: Load PNG Type_7 Mailmark2D barcode, decode, extract ItemID, and save to text file
// Description: Demonstrates loading a PNG image containing a Mailmark2D Type_7 barcode, decoding it with BarCodeReader, parsing the complex codetext, extracting the ItemID, and writing the value to a text file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode processing category. It shows how to generate a Mailmark2D barcode, read it using BarCodeReader with DecodeType.DataMatrix, and parse the result with ComplexCodetextReader. Developers working with postal barcodes, Mailmark, or other complex symbologies can use these APIs to extract structured data such as ItemID, SupplyChainID, or custom content.
// Prompt: Load PNG Type_7 barcode with CustomerContent, decode using BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract ItemID, and save to text file.
// Tags: mailmark2d, datamatrix, barcode decoding, complex barcode, itemid extraction, aspose.barcode, png, file output

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Provides an example of generating, reading, and extracting data from a Mailmark2D Type_7 barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that ensures a sample barcode image exists, decodes it, extracts the ItemID, and saves it to a text file.
    /// </summary>
    static void Main()
    {
        string imagePath = "Mailmark2D_Type7.png";
        string outputPath = "ItemID.txt";

        // Ensure the barcode image exists; generate a sample if missing
        if (!File.Exists(imagePath))
        {
            var mailmark2D = new Mailmark2DCodetext
            {
                InformationTypeID = "0",
                VersionID = "1",
                Class = "1",
                RTSFlag = "0",
                SupplyChainID = 384224,
                ItemID = 123456,
                DestinationPostCodeAndDPS = "EF61AH8T ",
                DataMatrixType = Mailmark2DType.Type_7,
                CustomerContent = "CUST01"
            };

            // Generate the barcode image with a specific X-dimension
            using (var generator = new ComplexBarcodeGenerator(mailmark2D))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Read and decode the Mailmark 2D barcode from the PNG file
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                // Parse the complex codetext to obtain structured Mailmark2D data
                var decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded == null)
                    continue;

                // Extract the ItemID and write it to the output text file
                string itemIdText = decoded.ItemID.ToString();
                File.WriteAllText(outputPath, itemIdText);
                Console.WriteLine($"Extracted ItemID: {itemIdText}");
                break; // Assuming only one barcode needed
            }
        }
    }
}