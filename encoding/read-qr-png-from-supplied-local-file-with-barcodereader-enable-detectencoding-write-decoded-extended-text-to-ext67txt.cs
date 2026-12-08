// Title: Read QR Code from PNG and Save Decoded Text to File
// Description: Demonstrates how to read a QR code image using Aspose.BarCode's BarCodeReader, enable encoding detection, and write the decoded text to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with DecodeType.QR, BarcodeSettings.DetectEncoding, and file I/O. Developers working with QR code scanning, data extraction, and batch processing often need to detect character encoding and store results, making this pattern common in automation scripts and backend services.
// Prompt: Read the QR PNG from a supplied local file with BarCodeReader, enable DetectEncoding, write decoded extended text to ext67.txt.
// Tags: qr,barcode,recognition,decode,encoding,detection,file-output,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a QR code from a PNG file, detects its encoding,
/// and writes the decoded text to a .txt file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts an optional command‑line argument specifying the QR image path.
    /// </summary>
    /// <param name="args">Command‑line arguments.</param>
    static void Main(string[] args)
    {
        // Determine input file path: use argument if provided, otherwise default to "qr.png" in the current directory.
        string inputPath;
        if (args.Length > 0 && !string.IsNullOrWhiteSpace(args[0]))
        {
            inputPath = args[0];
        }
        else
        {
            inputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr.png");
        }

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Build the output file path in the same folder as the input image.
        string outputPath = Path.Combine(Path.GetDirectoryName(inputPath) ?? Directory.GetCurrentDirectory(), "ext67.txt");

        // Initialize the barcode reader for QR codes.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.QR))
        {
            // Enable automatic detection of character encoding.
            reader.BarcodeSettings.DetectEncoding = true;

            // Read all barcodes found in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcode is detected, write an empty file and exit.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                File.WriteAllText(outputPath, string.Empty);
                return;
            }

            // Assume the first detected result is the desired QR code.
            string decodedText = results[0].CodeText ?? string.Empty;

            // Write the decoded text to the output file.
            File.WriteAllText(outputPath, decodedText);
            Console.WriteLine($"Decoded text written to: {outputPath}");
        }
    }
}