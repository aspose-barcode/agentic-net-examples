// Title: Extract CustomerContent from Mailmark2D Type 9 barcode in JPEG
// Description: Loads a JPEG image containing a Mailmark2D Type 9 barcode, decodes it, parses the Mailmark data, extracts the CustomerContent field, and saves it to a text file.
// Category-Description: This example demonstrates Aspose.BarCode barcode reading and complex barcode parsing. It uses BarCodeReader with DecodeType.DataMatrix to locate DataMatrix symbols, then leverages ComplexCodetextReader to interpret Mailmark2D codetext. Developers commonly use these APIs to extract structured information from specialized barcodes such as Mailmark for logistics and mailing applications.
// Prompt: Load JPEG Type_9 barcode, decode with BarCodeReader DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: datamatrix, mailmark2d, barcode reading, complex barcode, extract, text file, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates how to read a Mailmark2D Type 9 barcode from a JPEG image,
/// decode its codetext, extract the CustomerContent field, and write the result to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs image validation, barcode reading, codetext parsing,
    /// and file output of the extracted CustomerContent.
    /// </summary>
    static void Main()
    {
        // Path to the source JPEG image containing the Mailmark2D Type 9 barcode.
        string imagePath = "Mailmark2DType9.jpg";

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Destination file for the extracted CustomerContent.
        string outputPath = "CustomerContent.txt";

        // Initialize the barcode reader for DataMatrix symbols in the specified image.
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            // Iterate through all detected barcodes.
            foreach (var result in reader.ReadBarCodes())
            {
                // Attempt to parse the codetext as a Mailmark2D structure.
                Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark != null)
                {
                    // Retrieve the CustomerContent field; use empty string if null.
                    string content = mailmark.CustomerContent ?? string.Empty;

                    // Write the extracted content to the output text file.
                    File.WriteAllText(outputPath, content);
                    Console.WriteLine($"CustomerContent extracted and written to {outputPath}");
                    break; // Stop after processing the first valid Mailmark2D barcode.
                }
            }
        }
    }
}