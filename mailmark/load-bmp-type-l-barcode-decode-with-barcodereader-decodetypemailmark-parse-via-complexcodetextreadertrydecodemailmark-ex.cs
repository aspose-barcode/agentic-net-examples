// Title: Decode Mailmark barcode from BMP and save format to text file
// Description: Demonstrates loading a BMP Type L (Mailmark) barcode, decoding it with BarCodeReader, parsing the complex codetext, extracting the Format property, and writing the result to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on Mailmark (postal) symbology. It showcases the BarCodeReader class with DecodeType.Mailmark and the ComplexCodetextReader for parsing complex codetext structures. Developers often need to extract specific fields such as the Format from Mailmark barcodes for postal automation and data integration tasks.
// Prompt: Load BMP Type L barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, extract Format property, and write to text file.
// Tags: mailmark, barcode, decoding, complexcodetext, format, aspnet, aspose.barcode, bmp, file-output

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that reads a Mailmark barcode from a BMP file,
/// extracts its Format property, and writes the value to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input BMP file containing the Mailmark barcode and output text file path.
        string inputPath = "Mailmark4State.bmp";
        string outputPath = "MailmarkFormat.txt";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize BarCodeReader for Mailmark decoding.
        using (var reader = new BarCodeReader(inputPath, DecodeType.Mailmark))
        {
            // Read all detected barcodes from the image.
            var results = reader.ReadBarCodes();

            // Ensure at least one Mailmark barcode was found.
            if (results.Length == 0)
            {
                Console.WriteLine("No Mailmark barcode detected.");
                return;
            }

            // Retrieve the raw codetext of the first detected barcode.
            var codeText = results[0].CodeText;

            // Parse the complex Mailmark codetext into a structured object.
            var mailmark = ComplexCodetextReader.TryDecodeMailmark(codeText);
            if (mailmark == null)
            {
                Console.WriteLine("Failed to parse Mailmark codetext.");
                return;
            }

            // Extract the Format property and convert it to string.
            string formatValue = mailmark.Format.ToString();

            // Write the extracted format value to the output text file.
            File.WriteAllText(outputPath, formatValue);
            Console.WriteLine($"Mailmark Format written to {outputPath}");
        }
    }
}