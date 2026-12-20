// Title: Decode Mailmark Type L Barcode and Save ItemID to Text File
// Description: Loads a PNG image containing a Mailmark Type L barcode, decodes it, extracts the ItemID, and writes the value to a text file.
// Category-Description: This example demonstrates Aspose.BarCode's barcode recognition capabilities for complex symbologies, specifically Mailmark Type L. It uses BarCodeReader to locate and read the barcode, ComplexCodetextReader to parse the structured codetext, and standard .NET I/O to persist extracted data. Developers working with postal or logistics solutions often need to decode Mailmark barcodes and retrieve fields such as ItemID for downstream processing.
// Prompt: Load PNG Type L barcode XDimension 4, decode via BarCodeReader DecodeType.Mailmark, parse with ComplexCodetextReader.TryDecodeMailmark, extract ItemID, and save to text file.
// Tags: mailmark, barcode, decoding, itemid, text file, aspose.barcode, complexcodetextreader, barcodereader

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates how to read a Mailmark Type L barcode from an image,
/// extract the ItemID, and write it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode decoding and file output.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string imagePath = "mailmarkL.png";
        string outputPath = "ItemID.txt";

        // Verify that the image file exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize BarCodeReader to decode Mailmark barcodes from the image
        using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            bool itemFound = false;

            // Iterate through all detected barcodes in the image
            foreach (var result in reader.ReadBarCodes())
            {
                // Attempt to parse the complex Mailmark codetext
                var mailmark = ComplexCodetextReader.TryDecodeMailmark(result.CodeText);
                if (mailmark == null)
                    continue; // Not a valid Mailmark, skip to next result

                // Extract the ItemID from the parsed Mailmark object
                int itemId = mailmark.ItemID;

                // Write the ItemID to the specified text file (overwrite if exists)
                using (var writer = new StreamWriter(outputPath, false))
                {
                    writer.WriteLine(itemId);
                }

                Console.WriteLine($"ItemID {itemId} written to {outputPath}");
                itemFound = true;
                break; // Stop after processing the first valid Mailmark barcode
            }

            // Inform the user if no Mailmark barcode was decoded
            if (!itemFound)
            {
                Console.WriteLine("No Mailmark barcode decoded.");
            }
        }
    }
}