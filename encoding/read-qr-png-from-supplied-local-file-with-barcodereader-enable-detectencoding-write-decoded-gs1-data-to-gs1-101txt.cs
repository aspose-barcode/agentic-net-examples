// Title: Read QR Code from PNG and Export GS1 Data to Text File
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to read a QR code image, enable encoding detection, and save the decoded GS1 payload to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading category, illustrating how to configure BarCodeReader for QR decoding, enable DetectEncoding, and handle the resulting CodeText. Typical use cases include extracting GS1 data from QR symbols in logistics or retail applications. Developers often need to read barcodes from files, adjust reader settings, and write the decoded information to external storage.
// Prompt: Read the QR PNG from a supplied local file with BarCodeReader, enable DetectEncoding, write decoded GS1 data to gs1_101.txt.
// Tags: qr,barcode,reading,gs1,aspose.barcode,decode,output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a QR code image, enables encoding detection,
/// and writes the decoded GS1 data to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts an optional command‑line argument specifying the input PNG file.
    /// </summary>
    /// <param name="args">Command‑line arguments.</param>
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

        // Define the output text file that will contain the decoded GS1 data.
        string outputPath = "gs1_101.txt";

        // Initialize BarCodeReader for QR decoding using the specified image file.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.QR))
        {
            // Enable automatic detection of character encoding for the barcode content.
            reader.BarcodeSettings.DetectEncoding = true;

            // Perform the barcode reading operation.
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Extract the decoded text (GS1 data) from the first result.
            string decodedText = results[0].CodeText ?? string.Empty;

            // Write the decoded text to the output file.
            File.WriteAllText(outputPath, decodedText);
            Console.WriteLine($"Decoded GS1 data written to {outputPath}");
        }
    }
}