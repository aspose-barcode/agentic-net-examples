// Title: Decode Mailmark barcode from TIFF and extract format
// Description: Demonstrates loading a TIFF Type C image containing a Mailmark barcode, decoding it with BarCodeReader, parsing the codetext using ComplexCodetextReader, and writing the extracted Format property to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on Mailmark (Type C) barcode processing. It showcases the use of BarCodeReader with DecodeType.Mailmark and ComplexCodetextReader to interpret complex codetext structures. Developers working with postal barcodes, document automation, or bulk image processing often need to extract specific data fields such as the Format from Mailmark symbols.
// Prompt: Load TIFF Type C barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, extract Format property, and write to text file.
// Tags: barcode, mailmark, tiff, decode, format, aspose.barcode, file-output

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that reads a Mailmark barcode from a TIFF image,
/// extracts its Format property, and writes the result to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the input image path and the output text file path.
        string imagePath = "mailmark.tif";
        string outputPath = "MailmarkFormat.txt";

        // Verify that the specified image file exists before proceeding.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for Mailmark decoding.
        using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            // Read all Mailmark barcodes present in the image.
            var results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit.
            if (results.Length == 0)
            {
                Console.WriteLine("No Mailmark barcode detected.");
                return;
            }

            // Process each detected barcode result.
            foreach (var result in results)
            {
                // Attempt to decode the complex Mailmark codetext.
                var mailmark = ComplexCodetextReader.TryDecodeMailmark(result.CodeText);
                if (mailmark != null)
                {
                    // Build the content string containing the extracted Format.
                    string content = $"Format: {mailmark.Format}";

                    // Write the extracted format to the specified output file.
                    File.WriteAllText(outputPath, content);
                    Console.WriteLine($"Format extracted and written to {outputPath}");
                }
                else
                {
                    // Notify if the Mailmark codetext could not be decoded.
                    Console.WriteLine("Failed to decode Mailmark codetext.");
                }
            }
        }
    }
}