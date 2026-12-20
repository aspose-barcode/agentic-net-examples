// Title: Load PNG Type_29 Mailmark2D barcode, decode and extract ItemID
// Description: Demonstrates generating a Mailmark2D Type_29 barcode with custom content, reading it using BarCodeReader, parsing the codetext, and saving the extracted ItemID to a text file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of ComplexBarcodeGenerator to create a Mailmark2D barcode, BarCodeReader with DecodeType.DataMatrix to read the image, and ComplexCodetextReader to parse the complex codetext. Typical scenarios include postal automation, supply‑chain tracking, and any application that needs to embed and retrieve structured data in a DataMatrix barcode.
// Prompt: Load PNG Type_29 barcode with CustomerContent, decode via BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract ItemID, and save to text file.
// Tags: barcode, datamatrix, mailmark2d, generation, recognition, complexcodetext, itemid, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a Mailmark2D Type_29 barcode, reads it back,
/// extracts the ItemID from the decoded codetext, and writes the value to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, reading, decoding, and output.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the generated image and result file.
        string tempFolder = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the barcode image and the extracted ItemID text file.
        string imagePath = Path.Combine(tempFolder, "Mailmark2D_Type29.png");
        string outputPath = Path.Combine(tempFolder, "ItemID.txt");

        // Prepare the Mailmark2D codetext with required fields, including custom customer content.
        var mailmark2D = new Mailmark2DCodetext
        {
            InformationTypeID = "0",
            VersionID = "1",
            Class = "0",
            RTSFlag = "0",
            SupplyChainID = 384224,
            ItemID = 12345,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            DataMatrixType = Mailmark2DType.Type_29,
            CustomerContent = "CUST01"
        };

        // Generate the Mailmark2D barcode image and save it as PNG.
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4; // Set module size for better readability.
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Initialize a barcode reader configured for DataMatrix decoding.
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            // Iterate through all detected barcodes (there should be only one in this case).
            foreach (var result in reader.ReadBarCodes())
            {
                // Attempt to parse the complex Mailmark2D codetext.
                var decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded == null)
                    continue; // Skip if parsing fails.

                // Convert the extracted ItemID to string and write it to the output file.
                string itemIdText = decoded.ItemID.ToString();
                File.WriteAllText(outputPath, itemIdText);

                // Inform the user where the ItemID was saved.
                Console.WriteLine($"ItemID ({decoded.ItemID}) saved to: {outputPath}");
            }
        }
    }
}