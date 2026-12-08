// Title: Decode Mailmark Type L barcode from JPEG and save Format value
// Description: Demonstrates loading a JPEG image containing a Mailmark Type L barcode, decoding it with BarCodeReader, parsing the complex codetext, extracting the Format property, and writing the result to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on Mailmark symbology handling. It showcases the use of BarCodeReader with DecodeType.Mailmark and ComplexCodetextReader to interpret complex barcode data. Developers working with postal barcodes often need to extract specific fields such as the Format identifier, making this pattern useful for automated mail processing systems.
// Prompt: Load JPEG Type L barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, extract Format property, and write to text file.
// Tags: mailmark, barcode, decoding, format extraction, text file, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that reads a Mailmark Type L barcode from a JPEG image,
/// extracts its Format value, and writes the value to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string imagePath = "MailmarkTypeL.jpg";
        string outputPath = "MailmarkFormat.txt";

        // Verify that the input image exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize BarCodeReader to decode Mailmark barcodes from the image
        using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            // Read all detected barcodes
            var results = reader.ReadBarCodes();

            // Ensure at least one Mailmark barcode was found
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No Mailmark barcode detected.");
                return;
            }

            // Parse the complex codetext of the first detected barcode
            var mailmark = ComplexCodetextReader.TryDecodeMailmark(results[0].CodeText);
            if (mailmark == null)
            {
                Console.WriteLine("Failed to decode Mailmark codetext.");
                return;
            }

            // Extract the Format property and write it to the output file
            string formatValue = mailmark.Format.ToString();
            File.WriteAllText(outputPath, formatValue);
            Console.WriteLine($"Mailmark Format value written to {outputPath}");
        }
    }
}