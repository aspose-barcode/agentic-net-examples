// Title: Decode Swiss QR Code and extract debtor name
// Description: Reads a Swiss QR code image, decodes it with BarCodeReader, parses the complex codetext using ComplexCodetextReader, and writes the debtor's name to a text file.
// Category-Description: This example belongs to the Aspose.BarCode recognition and complex barcode processing category. It demonstrates how to use BarCodeReader (for QR decoding) together with ComplexCodetextReader (for parsing Swiss QR payment data). Typical use cases include extracting payment information from Swiss QR codes in invoicing or banking applications. Developers often need to read QR images, interpret structured payment data, and persist specific fields such as the debtor's name.
// Prompt: Read a supplied Swiss QR PNG qr_multi_debtor.png, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write Bill.Debtor.Name to multi_debtor.txt.
// Tags: swissqr, barcode, decoding, complexcodetext, aspose.barcode, fileoutput, payment

using System;
using System.IO;
using System.Text;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates how to read a Swiss QR code image, decode it, extract the debtor's name,
/// and write the result to a text file using Aspose.BarCode APIs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs the QR decoding, parsing, and file writing.
    /// </summary>
    static void Main()
    {
        // Ensure Unicode characters are displayed correctly in the console.
        Console.OutputEncoding = Encoding.Unicode;

        // Define input and output file paths.
        string inputFile = "qr_multi_debtor.png";
        string outputFile = "multi_debtor.txt";

        // Verify that the input image exists before proceeding.
        if (!File.Exists(inputFile))
        {
            Console.WriteLine($"Input file not found: {inputFile}");
            return;
        }

        // Variable to hold the extracted debtor name.
        string debtorName = null;

        // Initialize the barcode reader for QR codes.
        using (BarCodeReader reader = new BarCodeReader(inputFile, DecodeType.QR))
        {
            // Iterate through all detected barcodes in the image.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Attempt to parse the complex Swiss QR codetext.
                SwissQRCodetext swissResult = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                if (swissResult == null)
                    continue; // Not a Swiss QR code; skip to the next result.

                // Check if the debtor name is present in the parsed data.
                if (swissResult.Bill?.Debtor?.Name != null)
                {
                    debtorName = swissResult.Bill.Debtor.Name;
                    break; // Debtor name found; no need to process further barcodes.
                }
            }
        }

        // If a debtor name was successfully extracted, write it to the output file.
        if (debtorName != null)
        {
            try
            {
                File.WriteAllText(outputFile, debtorName);
                Console.WriteLine($"Debtor name written to {outputFile}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write output file: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("Debtor name not found in the QR code.");
        }
    }
}