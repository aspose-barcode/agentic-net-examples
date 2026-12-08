// Title: Read DataMatrix barcode from PNG and save decoded text
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to decode a DataMatrix image file and write the extracted text to a .txt file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to configure BarCodeReader settings such as DetectEncoding, read a specific symbology (DataMatrix), and output the result. Developers often need to extract encoded information from images for inventory, tracking, or data entry automation, and this pattern illustrates the typical workflow using DecodeType, BarcodeSettings, and BarCodeResult classes.
// Prompt: Read the DataMatrix PNG from a supplied local file with BarCodeReader, enable DetectEncoding, write decoded text to dm90.txt.
// Tags: datamatrix, barcode-reader, decode, text-output, aspose-barcodes

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a DataMatrix barcode from a PNG file,
/// enables encoding detection, and writes the decoded text to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional file path argument; defaults to "datamatrix.png".
    /// Decodes the first DataMatrix barcode found and saves the result to "dm90.txt".
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input image path.</param>
    static void Main(string[] args)
    {
        // Determine input file path: use first argument if provided, otherwise default.
        string inputPath = args.Length > 0 ? args[0] : "datamatrix.png";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Define output file path and a variable to hold the decoded text.
        string outputPath = "dm90.txt";
        string decodedText = null;

        // Initialize BarCodeReader for DataMatrix symbology.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
        {
            // Enable automatic detection of the text encoding used in the barcode.
            reader.BarcodeSettings.DetectEncoding = true;

            // Read barcodes from the image; take the first result.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                decodedText = result.CodeText;
                break; // Only need the first barcode.
            }
        }

        // If a barcode was successfully decoded, write the text to the output file.
        if (decodedText != null)
        {
            File.WriteAllText(outputPath, decodedText);
            Console.WriteLine($"Decoded text written to {outputPath}");
        }
        else
        {
            Console.WriteLine("No barcode detected.");
        }
    }
}