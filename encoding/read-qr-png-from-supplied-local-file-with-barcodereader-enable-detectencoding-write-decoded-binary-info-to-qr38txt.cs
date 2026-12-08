// Title: Read QR Code PNG and Save Binary Data to File
// Description: Demonstrates how to read a QR code image using Aspose.BarCode.BarCodeReader, enable encoding detection, and write the decoded binary payload to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading category, showcasing the use of BarCodeReader, BarcodeSettings, and DecodeType to extract data from QR symbols. Typical use cases include processing scanned QR images, retrieving embedded binary information, and persisting it for downstream processing. Developers working with barcode recognition often need to enable DetectEncoding to correctly interpret encoded data and handle the resulting byte arrays.
// Prompt: Read the QR PNG from a supplied local file with BarCodeReader, enable DetectEncoding, write decoded binary info to qr38.txt.
// Tags: qr, barcode, reading, binary, aspose.barcode, decode, file-io

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a QR code image, detects its encoding,
/// and writes the decoded binary data to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Accepts an optional command‑line argument specifying the path to the QR image.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the image file path.</param>
    static void Main(string[] args)
    {
        // Determine the input image path; default to "qr.png" if not provided.
        string imagePath = args.Length > 0 ? args[0] : "qr.png";

        // Define the output file where the binary payload will be saved.
        string outputPath = "qr38.txt";

        // Verify that the specified image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for QR codes using the provided image.
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            // Enable automatic detection of the barcode's character encoding.
            reader.BarcodeSettings.DetectEncoding = true;

            // Attempt to read all barcodes present in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Extract the raw binary data (CodeBytes) from the first detected barcode.
            byte[] codeBytes = results[0].CodeBytes;

            // Ensure that binary data was actually retrieved.
            if (codeBytes == null || codeBytes.Length == 0)
            {
                Console.WriteLine("No binary data found in the barcode.");
                return;
            }

            // Write the binary payload to the output file.
            File.WriteAllBytes(outputPath, codeBytes);
            Console.WriteLine($"Decoded binary data written to {outputPath}");
        }
    }
}