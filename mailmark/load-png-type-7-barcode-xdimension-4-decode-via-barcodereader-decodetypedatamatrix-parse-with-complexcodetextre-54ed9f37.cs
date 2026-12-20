// Title: Generate and decode Mailmark 2D Type 7 barcode and extract ItemID
// Description: Demonstrates creating a Mailmark 2D Type 7 barcode with a 4‑pixel XDimension, decoding it using BarCodeReader, parsing the complex codetext, and saving the extracted ItemID to a text file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode operations category. It showcases the use of ComplexBarcodeGenerator for barcode creation, BarCodeReader with DecodeType.DataMatrix for recognition, and ComplexCodetextReader for parsing Mailmark 2D codetext. Developers working with postal or logistics barcodes often need to generate, read, and extract specific fields such as ItemID from Mailmark symbols.
// Prompt: Load PNG Type_7 barcode XDimension 4, decode via BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract ItemID, and save to text file.
// Tags: mailmark, datamatrix, barcode generation, barcode decoding, complexbarcode, itemid, png, csharp

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Program that generates a Mailmark 2D Type 7 barcode (if missing), decodes it, extracts the ItemID, and writes it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Performs generation, decoding, parsing and output of the ItemID.
    /// </summary>
    static void Main()
    {
        string imagePath = "mailmark2d_type7.png";
        string outputPath = "ItemID.txt";

        // Generate a sample Mailmark 2D Type 7 barcode if it does not already exist
        if (!File.Exists(imagePath))
        {
            var mailmark2d = new Mailmark2DCodetext
            {
                // Minimal required fields for generation (others use defaults)
                DataMatrixType = Mailmark2DType.Type_7,
                CustomerContent = "CUST01"
            };

            using (var generator = new ComplexBarcodeGenerator(mailmark2d))
            {
                // Set the XDimension to 4 pixels as required
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Read and decode the barcode using DataMatrix decoding mode
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                // Parse the complex codetext to obtain Mailmark 2D specific data
                var decoded = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (decoded == null)
                    continue;

                // Extract the ItemID and write it to a text file
                int itemId = decoded.ItemID;
                File.WriteAllText(outputPath, itemId.ToString());
                Console.WriteLine($"Extracted ItemID: {itemId}");
            }
        }
    }
}