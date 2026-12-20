// Title: Decode Mailmark 2D Type_7 barcode and extract ItemID
// Description: This example loads a JPEG image containing a Type_7 Mailmark 2D barcode, decodes it with Aspose.BarCode's BarCodeReader using DecodeType.DataMatrix, parses the complex codetext, extracts the ItemID value, and saves it to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition combined with the ComplexBarcode API for processing Mailmark 2D symbologies. It shows how to use BarCodeReader, DecodeType, and ComplexCodetextReader to read DataMatrix barcodes, parse specialized codetext structures, and retrieve business data such as ItemID. Ideal for developers building mail processing, logistics, or inventory systems that need to extract information from Mailmark barcodes.
// Prompt: Load JPEG Type_7 barcode, decode with BarCodeReader DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, extract ItemID, and save to text file.
// Tags: barcode, datamatrix, mailmark, decode, extract, itemid, textfile, aspose.barcode, complexbarcode

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates decoding a Mailmark 2D Type_7 barcode from an image and extracting the ItemID.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Loads the image, reads the barcode, parses the codetext, and writes the ItemID to a file.
    /// </summary>
    static void Main()
    {
        // Path to the JPEG image that contains the Mailmark 2D Type_7 barcode.
        string imagePath = "mailmark2d_type7.jpg";

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the BarCodeReader to decode DataMatrix barcodes from the image.
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            bool found = false;

            // Iterate through all detected barcodes in the image.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Attempt to parse the codetext as a Mailmark 2D structure.
                Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark == null)
                {
                    // Not a Mailmark 2D barcode; continue searching.
                    continue;
                }

                // Write the extracted ItemID to a text file.
                string outputPath = "ItemID.txt";
                File.WriteAllText(outputPath, mailmark.ItemID.ToString());
                Console.WriteLine($"ItemID ({mailmark.ItemID}) saved to {outputPath}");

                found = true;
                // Stop after the first valid Mailmark 2D barcode is processed.
                break;
            }

            // Inform the user if no Mailmark 2D barcode was detected.
            if (!found)
                Console.WriteLine("No Mailmark 2D barcode detected in the image.");
        }
    }
}