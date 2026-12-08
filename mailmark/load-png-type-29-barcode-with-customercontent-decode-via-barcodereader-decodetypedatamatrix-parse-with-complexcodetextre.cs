// Title: Extract CustomerContent from a Mailmark2D Type_29 barcode image
// Description: This example loads a PNG file containing a Mailmark2D Type_29 barcode, decodes it using BarCodeReader, parses the complex codetext, and writes the extracted CustomerContent to a text file.
// Category-Description: Demonstrates Aspose.BarCode complex barcode generation and recognition for Mailmark2D symbology. It uses ComplexBarcodeGenerator to create a Mailmark2D barcode, BarCodeReader with DecodeType.DataMatrix to read the image, and ComplexCodetextReader to parse the codetext. Developers working with postal barcodes often need to generate test images, decode them, and retrieve specific fields such as CustomerContent.
// Prompt: Load PNG Type_29 barcode with CustomerContent, decode via BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: mailmark2d, datamatrix, barcode generation, barcode recognition, customercontent, csharp, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating (if needed), decoding, and extracting the CustomerContent field from a Mailmark2D Type_29 barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a sample barcode image when missing, reads it, parses the complex codetext, and saves the CustomerContent to a file.
    /// </summary>
    static void Main()
    {
        // Paths for the input barcode image and the output text file
        string imagePath = "mailmark2d_type29.png";
        string outputPath = "CustomerContent.txt";

        // If the barcode image does not exist, generate it using ComplexBarcodeGenerator
        if (!File.Exists(imagePath))
        {
            var mailmark2d = new Mailmark2DCodetext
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

            // Create the barcode image with a specific X-dimension
            using (var generator = new ComplexBarcodeGenerator(mailmark2d))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Decode the barcode image and attempt to extract the CustomerContent field
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Parse the complex codetext into a Mailmark2DCodetext object
                Mailmark2DCodetext decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded != null && !string.IsNullOrEmpty(decoded.CustomerContent))
                {
                    // Write the extracted CustomerContent to the output file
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