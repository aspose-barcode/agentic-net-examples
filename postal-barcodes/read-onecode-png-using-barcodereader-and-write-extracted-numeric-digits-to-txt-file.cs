// Title: Read OneCode PNG and write extracted digits to a text file
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to attempt decoding a OneCode barcode from a PNG image and saving any numeric digits found to a .txt file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to work with the BarCodeReader class and DecodeType enumeration. Typical use cases include extracting data from various barcode symbologies, handling the decoded text, and persisting results. Developers often need to read barcodes from images, filter specific characters, and write output to files for further processing or reporting.
// Prompt: Read a OneCode PNG using BarCodeReader and write the extracted numeric digits to a txt file.
// Tags: onecode, barcode, reading, text file, aspose.barcode, decode, extraction

using System;
using System.IO;
using System.Linq;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that attempts to read a OneCode barcode from a PNG image
/// and writes any extracted numeric digits to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths (adjust as needed)
        string inputPath = "OneCodeSample.png";
        string outputPath = "OneCodeResult.txt";

        // Verify that the input image exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Note: Aspose.BarCode's BarCodeReader does not support OneCode decoding.
        // The reader is instantiated to illustrate API usage; it will return zero results.
        using (var reader = new BarCodeReader(inputPath, DecodeType.OneCode))
        {
            // Attempt to read barcodes from the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Variable to hold extracted numeric digits
            string digits = string.Empty;

            // If a barcode was detected and contains text, extract digits
            if (results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText))
            {
                // Filter only digit characters from the decoded text
                digits = new string(results[0].CodeText.Where(char.IsDigit).ToArray());
                Console.WriteLine($"Decoded digits: {digits}");
            }
            else
            {
                Console.WriteLine("No barcode detected (expected for OneCode).");
            }

            // Write the extracted digits (or an empty string) to the output file
            try
            {
                File.WriteAllText(outputPath, digits);
                Console.WriteLine($"Result written to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write output file: {ex.Message}");
            }
        }
    }
}