// Title: Decode Mailmark2D Type_7 barcode and extract customer content
// Description: Demonstrates loading a JPEG image containing a Type_7 Mailmark2D barcode, decoding it with BarCodeReader, parsing the complex codetext, and saving the extracted CustomerContent to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading and complex barcode parsing category. It showcases the use of BarCodeReader with DecodeType.DataMatrix, ComplexCodetextReader, and Mailmark2DCodetext to handle Mailmark2D symbology. Developers often need to read encoded postal data, extract specific fields, and persist them, making this pattern common in mail processing and logistics applications.
// Prompt: Load JPEG Type_7 barcode, decode with BarCodeReader DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: datamatrix, mailmark2d, decoding, complexcodetext, customercontent, fileoutput, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Program to read a Mailmark2D Type_7 barcode from an image, extract the CustomerContent field, and write it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional image path argument, decodes the barcode, and saves extracted content.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input image path.</param>
    static void Main(string[] args)
    {
        // Determine input image path (use argument if provided, otherwise default file name)
        string inputPath = args.Length > 0 ? args[0] : "Mailmark2DType7.jpg";

        // Define output text file path for the extracted CustomerContent
        string outputPath = "CustomerContent.txt";

        // Verify that the input file exists before attempting to read
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize BarCodeReader to decode DataMatrix barcodes from the image
        using (var reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
        {
            // Iterate through all detected barcodes in the image
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Attempt to parse the complex Mailmark2D codetext
                Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);

                // If parsing succeeded and CustomerContent is present, write it to the output file
                if (mailmark != null && !string.IsNullOrEmpty(mailmark.CustomerContent))
                {
                    File.WriteAllText(outputPath, mailmark.CustomerContent);
                    Console.WriteLine($"CustomerContent written to {outputPath}");
                    break; // Stop after processing the first valid barcode
                }
            }
        }
    }
}