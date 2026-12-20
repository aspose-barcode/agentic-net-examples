// Title: Decode Mailmark2D Type_7 barcode and extract ItemID
// Description: Demonstrates loading a PNG image containing a Type_7 Mailmark2D barcode, decoding it with Aspose.BarCode's BarCodeReader (DecodeType.DataMatrix), parsing the complex codetext to obtain the ItemID, and saving the result to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition and complex barcode parsing category. It showcases the use of BarCodeReader for DataMatrix decoding and ComplexCodetextReader for interpreting Mailmark2D codetext. Developers working with postal or logistics barcodes often need to extract specific fields such as ItemID from Mailmark2D symbols, and this pattern illustrates the typical workflow for such tasks.
// Prompt: Load PNG Type_7 barcode, decode with BarCodeReader DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, extract ItemID, and save to text file.
// Tags: datamatrix, mailmark2d, barcode, decode, extract, itemid, textfile, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that reads a Mailmark2D Type_7 barcode from a PNG file,
/// extracts the ItemID, and writes it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Path to the PNG image containing the barcode.
        string imagePath = "mailmark2d_type7.png";

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the BarCodeReader to decode DataMatrix symbols from the image.
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            // Iterate through all detected barcodes in the image.
            foreach (var result in reader.ReadBarCodes())
            {
                // Attempt to parse the codetext as a Mailmark2D structure.
                Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark == null)
                {
                    // If parsing fails, skip to the next barcode.
                    continue;
                }

                // Extract the ItemID from the parsed Mailmark2D object.
                int itemId = mailmark.ItemID;

                // Define the output text file path.
                string outputPath = "ItemID.txt";

                // Write the ItemID value to the text file.
                File.WriteAllText(outputPath, itemId.ToString());

                // Inform the user that the ItemID has been saved.
                Console.WriteLine($"ItemID {itemId} saved to {outputPath}");
            }
        }
    }
}