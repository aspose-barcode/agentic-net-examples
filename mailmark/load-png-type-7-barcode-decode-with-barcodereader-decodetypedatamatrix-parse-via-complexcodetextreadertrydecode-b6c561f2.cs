// Title: Decode Mailmark2D barcode from PNG and extract CustomerContent
// Description: Loads a PNG image containing a Type_7 Mailmark2D barcode, decodes it using DataMatrix reader, parses the complex codetext, extracts the CustomerContent field, and saves it to a text file.
// Category-Description: This example demonstrates Aspose.BarCode barcode recognition for complex 2‑D symbologies. It uses BarCodeReader with DecodeType.DataMatrix and ComplexCodetextReader to parse Mailmark2D codes, a common requirement for postal automation. Developers working with Aspose.BarCode can learn how to read DataMatrix barcodes, handle complex codetext, and export specific data fields such as CustomerContent.
// Prompt: Load PNG Type_7 barcode, decode with BarCodeReader DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: mailmark2d, datamatrix, barcode decoding, complexcodetextreader, customercontent, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates loading a PNG image containing a Mailmark2D barcode, decoding it,
/// extracting the CustomerContent, and writing the result to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode reading, parsing, and file output.
    /// </summary>
    static void Main()
    {
        // Path to the input PNG image that holds the Mailmark2D barcode.
        string inputPath = "mailmark2d.png";

        // Path where the extracted CustomerContent will be saved.
        string outputPath = "CustomerContent.txt";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure the reader to look for DataMatrix barcodes (Mailmark2D is a DataMatrix variant).
        BaseDecodeType decodeType = DecodeType.DataMatrix;

        // Create a BarCodeReader for the specified image and decode type.
        using (var reader = new BarCodeReader(inputPath, decodeType))
        {
            // Iterate through all detected barcodes in the image.
            foreach (var result in reader.ReadBarCodes())
            {
                // Attempt to parse the complex codetext as a Mailmark2D structure.
                var mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark != null)
                {
                    // Extract the CustomerContent field; use empty string if null.
                    string content = mailmark.CustomerContent ?? string.Empty;

                    // Write the extracted content to the output text file.
                    File.WriteAllText(outputPath, content);
                    Console.WriteLine($"CustomerContent written to {outputPath}");
                    return; // Exit after successfully processing the first valid barcode.
                }
            }
        }

        // No Mailmark2D barcode was found or decoded in the image.
        Console.WriteLine("No Mailmark2D barcode decoded.");
    }
}