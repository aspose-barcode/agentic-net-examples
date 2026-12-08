// Title: Read QR code from PNG and save decoded Unicode text
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to decode a QR code image and write the resulting Unicode string to a UTF‑8 text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to configure BarCodeReader for QR decoding, enable automatic character encoding detection, and extract the decoded text. Typical use cases include processing scanned QR images in desktop or server applications where the original data may contain Unicode characters. Developers often need to read barcodes from files, adjust settings like DetectEncoding, and persist results in various formats.
// Prompt: Read the QR PNG from a supplied local file with BarCodeReader, enable DetectEncoding, write decoded Unicode text to unicode40.txt.
// Tags: qr, barcode, read, decode, unicode, file-io, aspose.barcode, detection

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that reads a QR code from a PNG file, detects its encoding, and writes the decoded Unicode text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional file path argument; defaults to "qr.png". Decodes the QR code and saves the result as UTF‑8 text.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input image path.</param>
    static void Main(string[] args)
    {
        // Determine input file path: use first argument if provided, otherwise default to "qr.png".
        string inputPath = args.Length > 0 ? args[0] : "qr.png";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Build the output file path in the same directory as the input image.
        string outputPath = Path.Combine(
            Path.GetDirectoryName(inputPath) ?? Directory.GetCurrentDirectory(),
            "unicode40.txt");

        string decodedText = null;

        // Initialize BarCodeReader for QR decoding.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.QR))
        {
            // Enable automatic detection of the text encoding used in the QR code.
            reader.BarcodeSettings.DetectEncoding = true;

            // Read barcodes from the image; stop after the first result.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                decodedText = result.CodeText;
                break;
            }
        }

        // If no QR code was found, inform the user and exit.
        if (decodedText == null)
        {
            Console.WriteLine("No QR barcode detected in the image.");
            return;
        }

        // Write the decoded text to the output file using UTF‑8 encoding.
        File.WriteAllText(outputPath, decodedText, Encoding.UTF8);
        Console.WriteLine($"Decoded text written to: {outputPath}");
    }
}