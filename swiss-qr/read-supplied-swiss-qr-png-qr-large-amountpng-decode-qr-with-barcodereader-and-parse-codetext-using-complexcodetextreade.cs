// Title: Decode Swiss QR Code and extract bill amount
// Description: This example reads a Swiss QR code image, decodes it using Aspose.BarCode, parses the complex code text to obtain the bill information, and writes the amount value to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition combined with complex barcode parsing for Swiss QR payment codes. It showcases the BarCodeReader for QR decoding, ComplexCodetextReader for interpreting Swiss QR payloads, and typical file I/O for extracting payment details. Developers working with payment QR codes, invoice automation, or financial data extraction can use this pattern as a reference.
// Prompt: Read a supplied Swiss QR PNG qr_large_amount.png, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write Bill.Amount to large_amount.txt.
// Tags: swiss qr, barcode decoding, file output, aspose.barcode, complexcodetextreader, qr

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates decoding a Swiss QR code image and extracting the bill amount.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the QR image, decodes it, parses the Swiss QR payload, and writes the amount to a file.
    /// </summary>
    static void Main()
    {
        // Build the full path to the input PNG file located in the current directory.
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "qr_large_amount.png");

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for QR codes using the specified image.
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            // Attempt to read all barcodes present in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Process each detected barcode result.
            foreach (BarCodeResult result in results)
            {
                // Try to decode the complex Swiss QR code text.
                SwissQRCodetext swiss = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);

                // If decoding fails, continue to the next result.
                if (swiss == null)
                {
                    continue;
                }

                // Extract the amount from the decoded bill information.
                string amountText = swiss.Bill.Amount.ToString();

                // Define the output file path in the current directory.
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "large_amount.txt");

                // Write the amount value to the output text file.
                File.WriteAllText(outputPath, amountText);

                Console.WriteLine($"Amount written to {outputPath}");

                // Since the required data has been obtained, exit the loop.
                break;
            }
        }
    }
}