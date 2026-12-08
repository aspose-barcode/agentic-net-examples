// Title: Read DataMatrix C40 mode PNG and save decoded text
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to decode a DataMatrix barcode in C40 mode from a PNG file and write the extracted text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading category, focusing on decoding DataMatrix symbology with special encoding modes. It showcases the BarCodeReader class, DecodeType enumeration, and BarcodeSettings for enabling automatic encoding detection. Developers often need to extract encoded information from images in batch processes or automated pipelines, and this pattern illustrates typical usage for reading and persisting barcode data.
// Prompt: Read the DataMatrix special mode C40 PNG from a supplied local file with BarCodeReader, enable DetectEncoding, save decoded text to c40.txt.
// Tags: datamatrix, c40, barcode reading, decode, file input, file output, aspose.barcode, detectencoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a DataMatrix barcode (C40 mode) from a PNG file
/// and writes the decoded text to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional argument for the input image path,
    /// decodes the barcode, and saves the result to "c40.txt".
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input file path.</param>
    static void Main(string[] args)
    {
        // Determine input file path (use first argument or default to "c40.png")
        string inputPath = args.Length > 0 ? args[0] : "c40.png";
        // Define output text file path
        string outputPath = "c40.txt";

        // Verify that the input image exists before attempting to read
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create a BarCodeReader configured for DataMatrix decoding
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
        {
            // Enable automatic detection of the barcode's character encoding
            reader.BarcodeSettings.DetectEncoding = true;

            // Perform the barcode detection and decoding
            BarCodeResult[] results = reader.ReadBarCodes();

            // If at least one barcode was detected, write its text to the output file
            if (results != null && results.Length > 0)
            {
                // Save the first decoded text to the output file
                File.WriteAllText(outputPath, results[0].CodeText);
                Console.WriteLine($"Decoded text saved to {outputPath}");
            }
            else
            {
                Console.WriteLine("No barcode detected in the image.");
            }
        }
    }
}