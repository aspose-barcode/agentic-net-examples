// Title: Read QR Code from PNG and Save Decoded Text to File
// Description: Demonstrates how to use Aspose.BarCode's BarCodeReader to read a QR code from a PNG image, enable encoding detection, and write the decoded text to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading category, showcasing how to extract data from image files using the BarCodeReader class. It highlights key API components such as BarcodeSettings, DecodeType, and BarCodeResult, which are commonly used for scanning QR, DataMatrix, and other 2D symbologies in automation and data‑capture scenarios. Developers often need to read barcodes from files, detect character encoding, and persist the extracted information for further processing.
// Prompt: Read the QR PNG from a supplied local file with BarCodeReader, enable DetectEncoding, save decoded text to qr36.txt.
// Tags: qr, png, barcode, read, detectencoding, textfile, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a QR code from a PNG file, enables encoding detection,
/// and writes the decoded text to a .txt file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "qr.png";
        string outputPath = "qr36.txt";

        // Verify that the input image exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize BarCodeReader for QR decoding on the specified image.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.QR))
        {
            // Enable automatic detection of the text encoding used in the QR code.
            reader.BarcodeSettings.DetectEncoding = true;

            // Read all barcodes found in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected in the image.");
                return;
            }

            // Write each decoded text line to the output file.
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }

            Console.WriteLine($"Decoded text saved to '{outputPath}'.");
        }
    }
}