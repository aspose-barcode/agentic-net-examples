// Title: Decode Mailmark barcode from TIFF and extract ItemID
// Description: Demonstrates loading a TIFF Type C image containing a Mailmark barcode, decoding it with BarCodeReader, parsing the complex codetext, and saving the extracted ItemID to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on Mailmark (Complex) barcode decoding. It showcases the use of BarCodeReader with DecodeType.Mailmark, ComplexCodetextReader for parsing, and typical file I/O for output. Developers working with postal barcodes or complex symbologies can reference this pattern for extracting structured data from scanned images.
// Prompt: Load TIFF Type C barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, extract ItemID, and save to text file.
// Tags: mailmark, barcode, decoding, complexcodetext, itemid, tiff, aspose.barcode, file-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates decoding a Mailmark barcode from a TIFF image and extracting the ItemID.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the barcode, parses the Mailmark codetext, and writes the ItemID to a file.
    /// </summary>
    static void Main()
    {
        // Define input TIFF file containing the Mailmark barcode and output text file for the ItemID.
        string inputPath = "mailmarkC.tif";
        string outputPath = "ItemID.txt";

        // Verify that the input file exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize BarCodeReader for Mailmark decoding.
        using (var reader = new BarCodeReader(inputPath, DecodeType.Mailmark))
        {
            // Read all barcodes found in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Ensure at least one barcode was detected.
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcode detected in the image.");
                return;
            }

            // Parse the complex Mailmark codetext from the first detected barcode.
            MailmarkCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark(results[0].CodeText);
            if (mailmark == null)
            {
                Console.WriteLine("Failed to parse Mailmark codetext.");
                return;
            }

            // Extract the ItemID and write it to the output file.
            string itemIdText = mailmark.ItemID.ToString();
            File.WriteAllText(outputPath, itemIdText);
            Console.WriteLine($"ItemID ({itemIdText}) saved to {outputPath}");
        }
    }
}