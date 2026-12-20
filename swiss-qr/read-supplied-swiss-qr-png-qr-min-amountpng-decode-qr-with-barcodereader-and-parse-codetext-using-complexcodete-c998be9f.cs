// Title: Decode Swiss QR Code and Extract Minimum Amount
// Description: Demonstrates reading a Swiss QR code image, decoding it with BarCodeReader, parsing the complex code text, and writing the bill amount to a text file.
// Category-Description: This example belongs to the Aspose.BarCode recognition and complex barcode processing category. It showcases the use of BarCodeReader for QR decoding, ComplexCodetextReader for parsing Swiss QR payloads, and typical file I/O to persist extracted data. Developers working with payment QR codes, especially Swiss QR standards, often need to extract structured information such as billing amounts, account details, or references using these APIs.
// Prompt: Read a supplied Swiss QR PNG qr_min_amount.png, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write Bill.Amount to min_amount.txt.
// Tags: swiss-qr, barcode-decoding, file-output, barcodereader, complexcodetextreader

using System;
using System.IO;
using System.Text;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that reads a Swiss QR code image, extracts the bill amount,
/// and writes the amount to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path.
        string inputPath = "qr_min_amount.png";
        string outputPath = "min_amount.txt";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Ensure console can display Unicode characters correctly.
        Console.OutputEncoding = Encoding.Unicode;

        // Initialize BarCodeReader to decode QR codes from the specified image.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.QR))
        {
            // Iterate through all detected barcodes (there should be only one QR code).
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Attempt to parse the Swiss QR code payload.
                SwissQRCodetext swissResult = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                if (swissResult == null)
                {
                    // If parsing fails, continue to the next result (if any).
                    continue;
                }

                // Extract the amount from the parsed bill information.
                decimal amount = swissResult.Bill.Amount;

                // Write the amount to the output file.
                File.WriteAllText(outputPath, amount.ToString());

                // Inform the user that the operation succeeded.
                Console.WriteLine($"Amount written to {outputPath}: {amount}");

                // Since the required data has been processed, exit the loop.
                break;
            }
        }
    }
}