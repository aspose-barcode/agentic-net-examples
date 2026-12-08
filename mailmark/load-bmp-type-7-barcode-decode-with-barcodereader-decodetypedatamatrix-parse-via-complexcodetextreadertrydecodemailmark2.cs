// Title: Decode Mailmark 2D Type_7 barcode and extract CustomerContent
// Description: Demonstrates loading a BMP image containing a Mailmark 2D Type_7 barcode, decoding it with Aspose.BarCode's DataMatrix reader, parsing the complex codetext to retrieve the CustomerContent field, and writing the extracted values to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition and complex barcode parsing category. It showcases the use of BarCodeReader with DecodeType.DataMatrix and ComplexCodetextReader to handle Mailmark 2D barcodes, a common requirement for processing postal and logistics data. Developers often need to extract specific fields such as CustomerContent from complex codetext for downstream processing or reporting.
// Prompt: Load BMP Type_7 barcode, decode with BarCodeReader DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: mailmark, datamatrix, barcode, decoding, complexcodetext, customercontent, aspose.barcode, csharp, file-io

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that reads a Mailmark 2D Type_7 barcode from a BMP file,
/// extracts the CustomerContent field, and writes it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Build full paths for the input image and the output text file.
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "Mailmark2DType7.bmp");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CustomerContent.txt");

        // Verify that the BMP image exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Configure the reader to look for DataMatrix barcodes.
        BaseDecodeType decodeType = DecodeType.DataMatrix;

        // Open the image with BarCodeReader and read all detected barcodes.
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were found, inform the user and exit.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Collect CustomerContent values from each decoded barcode.
            List<string> contents = new List<string>();
            foreach (BarCodeResult result in results)
            {
                // Attempt to parse the complex codetext as a Mailmark2D structure.
                Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark != null && !string.IsNullOrEmpty(mailmark.CustomerContent))
                {
                    contents.Add(mailmark.CustomerContent);
                    Console.WriteLine($"CustomerContent: {mailmark.CustomerContent}");
                }
            }

            // Write the extracted CustomerContent strings to the output file if any were found.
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