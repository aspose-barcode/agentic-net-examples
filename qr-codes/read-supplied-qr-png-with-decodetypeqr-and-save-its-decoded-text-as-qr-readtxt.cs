// Title: Read QR code from PNG and save decoded text to file
// Description: Demonstrates how to load a QR code image, decode its content using Aspose.BarCode, and write the result to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with DecodeType.QR. It shows typical steps for reading QR symbology, extracting the encoded string, and persisting it, which developers often need when processing scanned documents or automating data capture workflows.
// Prompt: Read a supplied QR PNG with DecodeType.QR and save its decoded text as "qr_read.txt".
// Tags: qr, barcode, decode, file-io, aspose.barcode, barcodereader, qrcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a QR code from an image file and saving the decoded text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Decodes QR code from "qr.png" and writes result to "qr_read.txt".
    /// </summary>
    static void Main(string[] args)
    {
        // Define input image path and output text file path
        string imagePath = "qr.png";
        string outputPath = "qr_read.txt";

        // Verify that the input image file exists
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        string decodedText = null;

        // Initialize BarCodeReader for QR decoding
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            // Iterate through detected barcodes (expecting only one QR code)
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                decodedText = result.CodeText; // Capture the decoded text
                break; // Exit after first result
            }
        }

        // If a QR code was successfully decoded, write the text to the output file
        if (decodedText != null)
        {
            File.WriteAllText(outputPath, decodedText);
            Console.WriteLine($"Decoded text saved to {outputPath}");
        }
        else
        {
            Console.WriteLine("No QR code detected.");
        }
    }
}