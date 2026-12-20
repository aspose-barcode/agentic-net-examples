// Title: Decode Mailmark2D Type 9 Barcode and Extract Customer Content
// Description: Demonstrates loading a BMP image containing a Type 9 Mailmark2D barcode, decoding it with BarCodeReader (DecodeType.DataMatrix), parsing the complex codetext, extracting the CustomerContent field, and writing the result to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition and complex barcode parsing category. It showcases the use of BarCodeReader for DataMatrix decoding and ComplexCodetextReader for interpreting Mailmark2D codetext. Developers working with postal barcodes, such as Mailmark, often need to extract embedded information like customer data, routing codes, or service details; this snippet illustrates the typical workflow using key API classes (BarCodeReader, ComplexCodetextReader, Mailmark2DCodetext) for such tasks.
// Prompt: Load BMP Type_9 barcode, decode with BarCodeReader DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: mailmark2d, datamatrix, barcode decoding, complexcodetext, aspose.barcode, c#, file output

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that reads a Mailmark2D Type 9 barcode from a BMP file,
/// extracts the CustomerContent field, and saves it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Performs image validation, barcode decoding, codetext parsing,
    /// and writes the extracted customer content to "CustomerContent.txt".
    /// </summary>
    static void Main()
    {
        // Path to the BMP image containing the Mailmark2D Type 9 barcode
        string imagePath = "mailmark2d_type9.bmp";

        // Verify that the image file exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Specify that we want to decode DataMatrix barcodes
        BaseDecodeType decodeType = DecodeType.DataMatrix;

        // Initialize the barcode reader with the image path and decode type
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            // Iterate through all detected barcodes in the image
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Attempt to parse the complex codetext as a Mailmark2D barcode
                Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark == null)
                {
                    // Not a Mailmark2D barcode; skip to the next result
                    continue;
                }

                // Retrieve the CustomerContent field (or use an empty string if null)
                string content = mailmark.CustomerContent ?? string.Empty;

                // Write the extracted content to a text file
                string outputPath = "CustomerContent.txt";
                File.WriteAllText(outputPath, content);
                Console.WriteLine($"CustomerContent written to {outputPath}");
            }
        }
    }
}