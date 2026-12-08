// Title: Load and Decode Mailmark2D Type_9 Barcode with CustomerContent
// Description: Demonstrates generating a Mailmark2D Type_9 barcode containing custom customer content, decoding it, extracting the content, and saving it to a text file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation and recognition category. It showcases the use of Mailmark2DCodetext, ComplexBarcodeGenerator, BarCodeReader, and ComplexCodetextReader to create and read Mailmark2D barcodes, a common requirement in logistics and supply‑chain applications where encoded routing and customer data must be processed programmatically. Developers often need to generate such barcodes, decode them, and extract embedded information for downstream systems.
// Prompt: Load PNG Type_9 barcode with CustomerContent, decode using BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: mailmark2d, datamatrix, barcode generation, barcode decoding, customercontent, aspose.barcode, complexbarcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a Mailmark2D Type_9 barcode with custom content,
/// decoding it, extracting the CustomerContent, and writing it to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for generated files
        string tempDir = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string imagePath = Path.Combine(tempDir, "mailmark2d_type9.png");
        string outputPath = Path.Combine(tempDir, "customerContent.txt");

        // Build Mailmark2D codetext with Type_9 and custom CustomerContent
        var mailmark2d = new Mailmark2DCodetext
        {
            InformationTypeID = "0",
            VersionID = "1",
            Class = "0",
            RTSFlag = "0",
            SupplyChainID = 384224,
            ItemID = 16563762,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            CustomerContent = "CUSTOM",
            DataMatrixType = Mailmark2DType.Type_9
        };

        // Generate the barcode image and save it as PNG
        using (var generator = new ComplexBarcodeGenerator(mailmark2d))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Decode the barcode and extract the CustomerContent value
        string customerContent = null;
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                var decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded != null)
                {
                    customerContent = decoded.CustomerContent;
                    break;
                }
            }
        }

        // Write the extracted content to a text file, or report failure
        if (customerContent != null)
        {
            File.WriteAllText(outputPath, customerContent);
            Console.WriteLine($"CustomerContent written to: {outputPath}");
        }
        else
        {
            Console.WriteLine("Failed to decode CustomerContent.");
        }
    }
}