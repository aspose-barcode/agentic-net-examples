// Title: Extract CustomerContent from a Mailmark2D Type_7 barcode image
// Description: Demonstrates generating a Mailmark2D Type_7 barcode with CustomerContent, saving it as PNG, decoding it, parsing the codetext, and writing the extracted CustomerContent to a text file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation and recognition category. It showcases the use of ComplexBarcodeGenerator to create Mailmark2D barcodes, BarCodeReader with DecodeType.DataMatrix for detection, and ComplexCodetextReader for parsing Mailmark2D codetext. Developers working with postal barcodes or custom data extraction can use these APIs to embed and retrieve structured information in barcode images.
// Prompt: Load PNG Type_7 barcode with CustomerContent, decode using BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: mailmark2d, datamatrix, barcode, generation, decoding, customercontent, textfile, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Mailmark2D Type_7 barcode, decoding it, extracting the CustomerContent, and saving it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, saving, reading, decoding, and output.
    /// </summary>
    static void Main()
    {
        // Define temporary file paths for the barcode image and the output text file.
        string imagePath = Path.Combine(Path.GetTempPath(), "Mailmark2D_Type7.png");
        string outputTextPath = Path.Combine(Path.GetTempPath(), "Mailmark2D_CustomerContent.txt");

        // Create a Mailmark2D codetext object with required fields, including CustomerContent (up to 6 characters).
        var mailmark2d = new Mailmark2DCodetext
        {
            InformationTypeID = "0",
            VersionID = "1",
            Class = "1",
            RTSFlag = "0",
            SupplyChainID = 384224,
            ItemID = 16563762,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            DataMatrixType = Mailmark2DType.Type_7,
            CustomerContent = "CUST01"
        };

        // Generate the barcode image using ComplexBarcodeGenerator and save it as PNG.
        using (var generator = new ComplexBarcodeGenerator(mailmark2d))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4; // Set module size.
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was successfully created.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Initialize a BarCodeReader to decode DataMatrix barcodes from the generated image.
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            // Iterate through all detected barcodes (there should be only one in this case).
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Parse the codetext using ComplexCodetextReader to obtain a Mailmark2DCodetext object.
                Mailmark2DCodetext decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded == null)
                {
                    continue; // Skip if parsing failed.
                }

                // Extract the CustomerContent field (or use an empty string if null) and write it to a text file.
                string customerContent = decoded.CustomerContent ?? string.Empty;
                File.WriteAllText(outputTextPath, customerContent);
                Console.WriteLine($"CustomerContent extracted and written to: {outputTextPath}");
                return; // Exit after processing the first valid barcode.
            }
        }

        // If no Mailmark2D barcode was detected, inform the user.
        Console.WriteLine("No Mailmark2D barcode detected.");
    }
}