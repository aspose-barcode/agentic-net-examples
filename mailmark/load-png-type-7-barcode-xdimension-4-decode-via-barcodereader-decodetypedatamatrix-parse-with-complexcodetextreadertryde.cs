// Title: Decode Mailmark2D Type_7 Barcode and Extract Customer Content
// Description: Loads a PNG image containing a Type_7 Mailmark2D barcode, decodes it using the DataMatrix reader, parses the complex codetext, extracts the CustomerContent field, and writes the result to a text file.
// Category-Description: This example demonstrates Aspose.BarCode barcode recognition and complex barcode parsing. It uses BarCodeReader to detect DataMatrix barcodes, ComplexCodetextReader to interpret Mailmark2D codetext, and Mailmark2DCodetext to access specific fields. Typical scenarios include extracting embedded information from Mailmark2D barcodes for mail processing or logistics applications. Developers working with advanced barcode symbologies often need to read, parse, and persist such data.
// Prompt: Load PNG Type_7 barcode XDimension 4, decode via BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: barcode, datamatrix, mailmark2d, complexcodetext, decode, extract, file-output, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates how to read a Mailmark2D Type_7 barcode from a PNG file,
/// decode its complex codetext, extract the CustomerContent field, and
/// write the extracted content to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs file validation, barcode decoding,
    /// codetext parsing, and output file generation.
    /// </summary>
    static void Main()
    {
        // Build the full path to the input PNG file located in the current directory.
        string inputFile = Path.Combine(Directory.GetCurrentDirectory(), "Mailmark2DType7.png");
        if (!File.Exists(inputFile))
        {
            // Inform the user if the expected input file is missing and exit.
            Console.WriteLine($"Input file not found: {inputFile}");
            return;
        }

        // Define the output text file path where extracted CustomerContent will be saved.
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "CustomerContent.txt");

        try
        {
            // Initialize BarCodeReader to decode DataMatrix barcodes from the input image.
            using (BarCodeReader reader = new BarCodeReader(inputFile, DecodeType.DataMatrix))
            {
                bool any = false; // Tracks whether any Mailmark2D barcode was successfully decoded.

                // Iterate through all detected barcodes in the image.
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Attempt to parse the complex codetext as a Mailmark2D structure.
                    Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                    if (mailmark == null)
                    {
                        // Skip results that are not Mailmark2D codetext.
                        continue;
                    }

                    // Retrieve the CustomerContent field; use empty string if null.
                    string content = mailmark.CustomerContent ?? string.Empty;

                    // Append the extracted content to the output file, followed by a newline.
                    File.AppendAllText(outputFile, content + Environment.NewLine);
                    any = true;
                }

                // Provide feedback based on whether any Mailmark2D barcode was processed.
                if (!any)
                {
                    Console.WriteLine("No Mailmark2D barcode decoded.");
                }
                else
                {
                    Console.WriteLine($"CustomerContent written to {outputFile}");
                }
            }
        }
        catch (Exception ex)
        {
            // Output any unexpected errors that occur during processing.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}