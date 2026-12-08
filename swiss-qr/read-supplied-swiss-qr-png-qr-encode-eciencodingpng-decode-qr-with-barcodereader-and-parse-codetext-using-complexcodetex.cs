// Title: Decode Swiss QR Code and write bill amount to file
// Description: Demonstrates how to read a Swiss QR barcode from a PNG image using Aspose.BarCode, parse its complex codetext, and save the extracted bill amount.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading and complex barcode parsing category. It showcases the BarCodeReader for QR decoding, the ComplexCodetextReader for interpreting Swiss QR codetext, and typical file I/O for persisting results. Developers working with payment QR codes or other complex symbologies can use these APIs to extract structured data such as amounts, account numbers, and references.
// Prompt: Read a supplied Swiss QR PNG qr_encode_eciencoding.png, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write Bill.Amount to encode_amount.txt.
// Tags: qr, swiss, barcode, decode, aspose.barcode, complexcodetextreader, file-io

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Program that decodes a Swiss QR code image, extracts the bill amount, and writes it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the QR image, decodes it, parses the Swiss QR codetext, and outputs the amount.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path
        string imagePath = "qr_encode_eciencoding.png";
        string outputPath = "encode_amount.txt";

        // Verify that the image file exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Set the decode type to QR for the BarCodeReader
        BaseDecodeType decodeType = DecodeType.QR;

        // Initialize the barcode reader with the image and decode type
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            // Read all barcodes found in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Check if any barcodes were detected
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Iterate through detected results to find a Swiss QR code
            foreach (var result in results)
            {
                // Attempt to parse the complex Swiss QR codetext
                SwissQRCodetext swiss = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                if (swiss == null)
                {
                    // Not a Swiss QR code; continue searching
                    continue;
                }

                // Extract the amount from the parsed bill information
                decimal amount = swiss.Bill.Amount;

                // Write the amount to the output file, handling any I/O errors
                try
                {
                    File.WriteAllText(outputPath, amount.ToString());
                    Console.WriteLine($"Amount written to {outputPath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to write amount: {ex.Message}");
                }

                // Amount written; exit the loop as we only need the first valid result
                break;
            }
        }
    }
}