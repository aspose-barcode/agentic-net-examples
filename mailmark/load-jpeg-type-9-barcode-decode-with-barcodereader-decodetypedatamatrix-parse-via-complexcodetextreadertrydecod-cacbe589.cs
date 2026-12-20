// Title: Decode Mailmark2D Type_9 barcode from JPEG and extract ItemID
// Description: Demonstrates loading a JPEG image containing a Type_9 Mailmark2D barcode, decoding it with BarCodeReader, parsing the complex codetext, and writing the extracted ItemID values to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on DataMatrix decoding and complex codetext parsing. It showcases the BarCodeReader, DecodeType, and ComplexCodetextReader classes, typical for scenarios where Mailmark2D barcodes need to be read from images and their structured data extracted for downstream processing.
// Prompt: Load JPEG Type_9 barcode, decode with BarCodeReader DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, extract ItemID, and save to text file.
// Tags: datamatrix, mailmark2d, barcode-reader, complex-codetext, file-io, csharp

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Program that reads a Mailmark2D Type_9 barcode from a JPEG file,
/// extracts the ItemID, and writes it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Performs file existence check, barcode decoding,
    /// codetext parsing, and output file creation.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path.
        string inputPath = "mailmark2d_type9.jpg";
        string outputPath = "ItemID.txt";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Set the decode type to DataMatrix for Mailmark2D barcodes.
        BaseDecodeType decodeType = DecodeType.DataMatrix;

        // Initialize the barcode reader with the image and decode type.
        using (var reader = new BarCodeReader(inputPath, decodeType))
        {
            var lines = new System.Collections.Generic.List<string>();

            // Iterate through all detected barcodes in the image.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Attempt to parse the complex codetext as a Mailmark2D structure.
                Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark == null)
                    continue; // Skip if parsing fails.

                // Store the extracted ItemID and output it to the console.
                lines.Add(mailmark.ItemID.ToString());
                Console.WriteLine($"Decoded ItemID: {mailmark.ItemID}");
            }

            // Write all extracted ItemIDs to the output file if any were found.
            if (lines.Count > 0)
                File.WriteAllLines(outputPath, lines);
            else
                Console.WriteLine("No Mailmark2D barcode data decoded.");
        }
    }
}