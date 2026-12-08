// Title: Decode Mailmark2D Type 7 barcode from a TIFF image and extract ItemID
// Description: Demonstrates loading a TIFF file containing a Type_7 Mailmark2D barcode, decoding it with BarCodeReader, parsing the complex codetext, and writing the extracted ItemID to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode decoding category, focusing on complex barcode types such as Mailmark2D. It showcases the use of BarCodeReader with DecodeType.DataMatrix and ComplexCodetextReader to interpret specialized symbologies. Developers working with postal or logistics barcodes often need to extract embedded data like ItemID, and this snippet provides a clear pattern for reading, parsing, and persisting that information.
// Prompt: Load TIFF Type_7 barcode, decode using BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract ItemID, and save to text file.
// Tags: datamatrix, mailmark2d, barcode, decode, aspose.barcode, tiff, file-output, complexcodetext

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that reads a Mailmark2D Type_7 barcode from a TIFF file,
/// extracts the ItemID, and saves it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input TIFF file path and output text file path.
        string tiffPath = "mailmark2d_type7.tif";
        string outputPath = "ItemID.txt";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Initialize the barcode reader for DataMatrix decoding on the TIFF image.
        using (var reader = new BarCodeReader(tiffPath, DecodeType.DataMatrix))
        {
            bool found = false;

            // Iterate through all detected barcodes in the image.
            foreach (var result in reader.ReadBarCodes())
            {
                // Attempt to parse the complex codetext as a Mailmark2D barcode.
                var mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark != null)
                {
                    // Extract the ItemID and write it to the output file.
                    int itemId = mailmark.ItemID;
                    File.WriteAllText(outputPath, itemId.ToString());
                    Console.WriteLine($"ItemID {itemId} saved to {outputPath}");
                    found = true;
                    break; // Stop after the first successful decode.
                }
            }

            // Inform the user if no Mailmark2D barcode was decoded.
            if (!found)
            {
                Console.WriteLine("No Mailmark2D barcode decoded.");
            }
        }
    }
}