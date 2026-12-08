// Title: Decode DataMatrix barcode from PNG and save text to file
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to read a DataMatrix barcode from a PNG image, enable automatic encoding detection, and write the decoded string to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to configure BarCodeReader settings (such as DetectEncoding) for DataMatrix symbology. Typical use cases include extracting encoded information from scanned images or files and persisting the result. Developers often need to read barcodes, handle different encodings, and output the data for further processing.
// Prompt: Read the DataMatrix PNG from a supplied local file with BarCodeReader, enable DetectEncoding, write decoded text to dm52.txt.
// Tags: datamatrix, barcode, read, detection, encoding, textfile, aspnet, aspnetcore, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program to read a DataMatrix barcode from a PNG file, detect its encoding, and write the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional command‑line argument for the input image path; defaults to "datamatrix.png".
    /// Writes the decoded barcode text to "dm52.txt".
    /// </summary>
    static void Main(string[] args)
    {
        // Determine input file path: use first argument if provided, otherwise default.
        string inputPath = args.Length > 0 ? args[0] : "datamatrix.png";
        // Define output text file path.
        string outputPath = "dm52.txt";

        // Verify that the input image exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize BarCodeReader for DataMatrix symbology.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
        {
            // Enable automatic detection of the barcode's character encoding.
            reader.BarcodeSettings.DetectEncoding = true;

            // Read all barcodes found in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // If at least one barcode is detected, write its text to the output file.
            if (results.Length > 0)
            {
                string decodedText = results[0].CodeText ?? string.Empty;
                File.WriteAllText(outputPath, decodedText);
                Console.WriteLine($"Decoded text written to {outputPath}");
            }
            else
            {
                Console.WriteLine("No barcode detected in the image.");
            }
        }
    }
}