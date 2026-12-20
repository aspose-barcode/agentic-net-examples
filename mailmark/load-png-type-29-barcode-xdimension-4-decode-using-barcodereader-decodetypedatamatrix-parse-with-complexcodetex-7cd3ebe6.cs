// Title: Decode Mailmark2D Type_29 barcode and extract ItemID
// Description: Demonstrates loading a PNG image containing a Type_29 Mailmark2D barcode, decoding it with BarCodeReader, parsing the complex codetext, and saving the extracted ItemID to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode decoding and complex codetext parsing category. It shows how to use BarCodeReader with DecodeType.DataMatrix, the ComplexCodetextReader for Mailmark2D, and basic file I/O. Typical use cases include extracting metadata such as ItemID from Mailmark2D barcodes in logistics or postal applications. Developers often need to read barcode images, interpret complex structures, and persist extracted values.
// Prompt: Load PNG Type_29 barcode XDimension 4, decode using BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract ItemID, and save to text file.
// Tags: datamatrix, mailmark2d, barcode decoding, complexcodetext, itemid extraction, file output, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates decoding a Mailmark2D Type_29 barcode from a PNG file,
/// extracting the ItemID, and writing it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Loads the image, reads the barcode,
    /// parses the Mailmark2D data, and saves the extracted ItemID.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path.
        string inputPath = "Mailmark2DType29.png";
        string outputPath = "ItemID.txt";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Variable to hold the extracted ItemID if decoding succeeds.
        int? extractedItemId = null;

        // Initialize BarCodeReader for DataMatrix decoding on the specified image.
        using (var reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
        {
            // Iterate through all detected barcodes in the image.
            foreach (var result in reader.ReadBarCodes())
            {
                // Attempt to parse the complex Mailmark2D codetext.
                var mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark != null)
                {
                    // If parsing succeeds, capture the ItemID and exit the loop.
                    extractedItemId = mailmark.ItemID;
                    break;
                }
            }
        }

        // If an ItemID was successfully extracted, write it to the output file.
        if (extractedItemId.HasValue)
        {
            File.WriteAllText(outputPath, extractedItemId.Value.ToString());
            Console.WriteLine($"ItemID {extractedItemId.Value} saved to {outputPath}");
        }
        else
        {
            // Inform the user that decoding or extraction failed.
            Console.WriteLine("No Mailmark2D barcode decoded or ItemID not found.");
        }
    }
}