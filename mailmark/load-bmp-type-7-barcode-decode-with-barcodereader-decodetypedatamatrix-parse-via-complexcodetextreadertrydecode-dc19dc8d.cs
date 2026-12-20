// Title: Decode Mailmark2D Type_7 barcode and extract CustomerContent
// Description: Demonstrates loading a BMP image containing a Type_7 Mailmark2D barcode, decoding it with BarCodeReader, parsing the complex codetext, and saving the extracted CustomerContent to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading and complex codetext parsing category. It shows how to use BarCodeReader with DecodeType.DataMatrix, the ComplexCodetextReader class, and Mailmark2DCodetext to retrieve specific fields from Mailmark2D barcodes. Developers working with postal or logistics barcodes often need to extract embedded customer data, and this snippet illustrates the typical workflow for such use cases.
// Prompt: Load BMP Type_7 barcode, decode with BarCodeReader DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: datamatrix, mailmark2d, complexcodetext, customercontent, read, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates decoding a Mailmark2D Type_7 barcode from a BMP file,
/// extracting the CustomerContent field, and writing it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Loads the image, reads the barcode,
    /// parses the complex codetext, and saves any found CustomerContent.
    /// </summary>
    static void Main()
    {
        // Path to the BMP image containing the Mailmark2D Type_7 barcode
        string imagePath = "Mailmark2D_Type7.bmp";

        // Path where extracted CustomerContent will be saved
        string outputPath = "CustomerContent.txt";

        // Verify that the image file exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize BarCodeReader for DataMatrix decoding
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            // Read all barcodes present in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Collect CustomerContent values from each decoded barcode
            var contents = new List<string>();
            foreach (var result in results)
            {
                // Attempt to parse the complex codetext as a Mailmark2D structure
                Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);

                // If parsing succeeded and CustomerContent is present, store it
                if (mailmark != null && !string.IsNullOrEmpty(mailmark.CustomerContent))
                {
                    contents.Add(mailmark.CustomerContent);
                    Console.WriteLine($"CustomerContent: {mailmark.CustomerContent}");
                }
            }

            // Write all extracted CustomerContent lines to the output file
            if (contents.Count > 0)
            {
                File.WriteAllLines(outputPath, contents);
                Console.WriteLine($"Customer content written to {outputPath}");
            }
            else
            {
                Console.WriteLine("No CustomerContent found.");
            }
        }
    }
}