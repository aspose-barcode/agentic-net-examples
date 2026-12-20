// Title: Decode Swiss QR Code and write creditor name to file
// Description: This example reads a Swiss QR Code image (PNG), decodes it using Aspose.BarCode's BarCodeReader, parses the complex codetext with ComplexCodetextReader, and saves the creditor's name to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition and complex barcode handling, focusing on Swiss QR Code (QR) decoding. It showcases the use of BarCodeReader, DecodeType, BarCodeResult, and ComplexCodetextReader to extract structured payment information, a common requirement for financial applications that need to process QR‑based invoices.
// Prompt: Read a supplied Swiss QR PNG qr_multi_creditor.png, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write Bill.Creditor.Name to multi_creditor.txt.
// Tags: swiss qr, barcode decoding, complexcodetextreader, aspose.barcode, file output

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates decoding a Swiss QR Code image and extracting the creditor's name.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the QR image, decodes it, extracts creditor name, and writes it to a file.
    /// </summary>
    static void Main()
    {
        // Ensure Unicode output for console messages.
        Console.OutputEncoding = Encoding.Unicode;

        // Define input and output file paths.
        string inputFile = "qr_multi_creditor.png";
        string outputFile = "multi_creditor.txt";

        // Verify that the input image exists before proceeding.
        if (!File.Exists(inputFile))
        {
            Console.WriteLine($"Input file not found: {inputFile}");
            return;
        }

        string creditorName = null;

        // Open the image with BarCodeReader configured for QR decoding.
        using (var reader = new BarCodeReader(inputFile, DecodeType.QR))
        {
            // Iterate through all detected barcodes (there should be only one QR code).
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Attempt to parse the complex Swiss QR codetext.
                SwissQRCodetext swissResult = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                if (swissResult != null && swissResult.Bill?.Creditor != null)
                {
                    // Extract the creditor's name and stop further processing.
                    creditorName = swissResult.Bill.Creditor.Name;
                    break;
                }
            }
        }

        // Write the extracted creditor name to the output file if found.
        if (creditorName != null)
        {
            File.WriteAllText(outputFile, creditorName);
            Console.WriteLine($"Creditor name written to {outputFile}");
        }
        else
        {
            Console.WriteLine("No Swiss QR Code with creditor information found.");
        }
    }
}