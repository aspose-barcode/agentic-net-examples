// Title: Read Micro QR M4 barcode from PNG and save decoded text
// Description: This example shows how to decode a Micro QR (M4) barcode stored in a PNG image using Aspose.BarCode and write the extracted text to a plain‑text file.
// Category-Description: The sample belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with a specific DecodeType (MicroQR). Developers often need to extract data from various 2‑D symbologies such as QR, DataMatrix, or Micro QR in automated scanning or batch processing scenarios. The example highlights key classes like BarCodeReader, BarCodeResult, and DecodeType, which are commonly used for reading barcodes from images, streams, or PDFs.
// Prompt: Read a supplied Micro QR M4 PNG with DecodeType.MicroQR and save its decoded text as "microqr_read.txt".
// Tags: microqr, barcode, read, decode, png, textfile, aspose.barcode, barcoderecognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a Micro QR M4 barcode from an image file and saving the decoded text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Decodes the barcode and writes the result to a text file.
    /// </summary>
    static void Main()
    {
        // Define input PNG file containing the Micro QR M4 barcode and output text file path.
        string inputPath = "microqr_m4.png";
        string outputPath = "microqr_read.txt";

        // Verify that the input file exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Specify the decode type for Micro QR barcodes.
        BaseDecodeType decodeType = DecodeType.MicroQR;

        // Create a BarCodeReader for the specified image and decode type.
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            // Read all barcodes found in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes are detected, write an empty file and exit.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                File.WriteAllText(outputPath, string.Empty);
                return;
            }

            // Assume the first detected barcode contains the desired text.
            string codeText = results[0].CodeText ?? string.Empty;

            // Save the decoded text to the output file.
            File.WriteAllText(outputPath, codeText);
            Console.WriteLine($"Decoded text saved to {outputPath}");
        }
    }
}