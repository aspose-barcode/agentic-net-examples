// Title: Load Mailmark2D Type 9 Barcode, Decode and Extract ItemID
// Description: Demonstrates generating a Mailmark2D Type 9 barcode with custom customer content, decoding it, parsing the Mailmark2D data, and saving the extracted ItemID to a text file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, focusing on complex barcode types such as Mailmark2D. It showcases the use of ComplexBarcodeGenerator for creating barcodes, BarCodeReader for decoding DataMatrix symbols, and ComplexCodetextReader for parsing complex codetext structures. Developers working with postal or logistics solutions often need to embed and retrieve detailed information like ItemID, CustomerContent, and supply chain identifiers using these APIs.
// Prompt: Load PNG Type_9 barcode with CustomerContent, decode using BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract ItemID, and save to text file.
// Tags: barcode, datamatrix, mailmark2d, generation, recognition, complexbarcode, itemid, txt, csharp

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates creating a Mailmark2D Type 9 barcode, decoding it, extracting the ItemID, and saving the result to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, reads and decodes it, then writes the extracted ItemID to a file.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Define file paths for the generated image and the output text file.
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "MailmarkDemo");
        Directory.CreateDirectory(outputDir);
        string imagePath = Path.Combine(outputDir, "Mailmark2D_Type9.png");
        string textPath = Path.Combine(outputDir, "ItemID.txt");

        // --------------------------------------------------------------------
        // Create Mailmark2D codetext with Type 9 and custom CustomerContent.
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
        // Generate the barcode image using ComplexBarcodeGenerator.
        // --------------------------------------------------------------------
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Read and decode the barcode from the generated PNG file.
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Parse the complex codetext to obtain a Mailmark2DCodetext object.
                Mailmark2DCodetext decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded == null)
                    continue;

                // ----------------------------------------------------------------
                // Extract the ItemID and write it to a text file.
                // ----------------------------------------------------------------
                string itemIdText = decoded.ItemID.ToString();
                File.WriteAllText(textPath, itemIdText);
                Console.WriteLine($"ItemID extracted and saved to: {textPath}");
                break; // Stop after processing the first valid barcode.
            }
        }
    }
}