// Title: Decode Mailmark2D Type_7 BMP and extract ItemID
// Description: Loads a BMP image containing a Type_7 Mailmark2D barcode, decodes it using Aspose.BarCode's DataMatrix reader, parses the complex codetext to retrieve the ItemID, and writes the values to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition and complex codetext parsing. This example belongs to the barcode decoding and data extraction category, showcasing the use of BarCodeReader with DecodeType.DataMatrix and ComplexCodetextReader for Mailmark2D symbology. Developers often need to read 2‑D postal barcodes, extract structured information such as ItemID, and persist it for further processing.
// Prompt: Load BMP Type_7 barcode, decode with BarCodeReader DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, extract ItemID, and save to text file.
// Tags: datamatrix, mailmark2d, barcode decoding, complexcodetext, itemid, text file, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that reads a Mailmark2D Type_7 barcode from a BMP file,
/// extracts the ItemID using complex codetext parsing, and saves the result to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts an optional command‑line argument specifying the input BMP file path.
    /// </summary>
    /// <param name="args">Command‑line arguments.</param>
    static void Main(string[] args)
    {
        // Determine input file path: use first argument if provided, otherwise default to "Mailmark2D_Type7.bmp".
        string inputPath = args.Length > 0 ? args[0] : "Mailmark2D_Type7.bmp";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Define the output text file that will contain the extracted ItemID values.
        string outputPath = "ItemID.txt";

        // Initialize BarCodeReader to decode DataMatrix barcodes from the specified image.
        using (var reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
        {
            // Perform the barcode detection and decoding.
            var results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Open a StreamWriter to write extracted ItemID values to the output file.
            using (var writer = new StreamWriter(outputPath, false))
            {
                // Iterate over each detected barcode result.
                foreach (var result in results)
                {
                    // Attempt to parse the complex codetext as a Mailmark2D structure.
                    Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);

                    // If parsing fails (null), skip to the next result.
                    if (mailmark == null)
                        continue;

                    // Write the extracted ItemID to the output file.
                    writer.WriteLine(mailmark.ItemID);

                    // Optionally, display the extracted ItemID on the console for immediate feedback.
                    Console.WriteLine($"Extracted ItemID: {mailmark.ItemID}");
                }
            }
        }

        // Notify the user that the extraction process has completed successfully.
        Console.WriteLine($"ItemID values saved to {outputPath}");
    }
}