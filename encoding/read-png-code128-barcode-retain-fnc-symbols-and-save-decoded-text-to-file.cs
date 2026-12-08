// Title: Read PNG Code128 barcode while retaining FNC symbols and save decoded text
// Description: This example shows how to decode a Code128 barcode from a PNG image, keep any FNC characters in the result, and write the decoded string to a text file.
// Category-Description: The sample belongs to the Aspose.BarCode barcode reading and decoding category, illustrating the use of BarCodeReader with DecodeType.Code128. It demonstrates typical scenarios such as extracting data from scanned images, preserving special function characters, and persisting results. Developers working with barcode recognition often need to configure settings like StripFNC and handle file I/O, which this example covers.
// Prompt: Read a PNG Code128 barcode, retain FNC symbols, and save decoded text to a file.
// Tags: code128, barcode, decoding, fnc, png, file-output, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a Code128 barcode from a PNG file, preserving FNC symbols, and writing the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional command‑line arguments for input image and output text file.
    /// </summary>
    /// <param name="args">args[0] – path to PNG image; args[1] – path to output text file.</param>
    static void Main(string[] args)
    {
        // Determine input and output paths, using defaults when arguments are missing
        string imagePath = args.Length > 0 ? args[0] : "code128.png";
        string outputPath = args.Length > 1 ? args[1] : "decoded.txt";

        // Verify that the image file exists before attempting to read
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for Code128 symbology
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            // Configure the reader to keep FNC symbols in the decoded text
            reader.BarcodeSettings.StripFNC = false;

            // Perform the recognition; may return multiple results
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were found, inform the user and exit
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Take the first result, ensure non‑null text, and write it to the output file
            string decodedText = results[0].CodeText ?? string.Empty;
            File.WriteAllText(outputPath, decodedText);
            Console.WriteLine($"Decoded text saved to {outputPath}");
        }
    }
}