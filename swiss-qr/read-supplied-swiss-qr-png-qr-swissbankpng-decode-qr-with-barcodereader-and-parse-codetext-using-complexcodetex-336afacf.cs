// Title: Decode Swiss QR Code and write creditor name to file
// Description: Demonstrates reading a Swiss QR code PNG, decoding it with Aspose.BarCode's BarCodeReader, parsing the complex QR payload, and saving the creditor's name to a text file.
// Category-Description: This example belongs to the Aspose.BarCode recognition and complex barcode processing category. It showcases the use of BarCodeReader for QR decoding, ComplexCodetextReader for parsing Swiss QR payment codes, and standard .NET file I/O. Developers working with payment QR codes, such as Swiss QR‑bills, often need to extract structured data like creditor information for further processing or reporting.
// Prompt: Read a supplied Swiss QR PNG qr_swissbank.png, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write Bill.Creditor.Name to swissbank_name.txt.
// Tags: qr, swiss, barcode, decoding, complexcodetext, aspnet, file-io

using System;
using System.IO;
using System.Text;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Program that decodes a Swiss QR code image and writes the creditor's name to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the QR image, decodes it, extracts the creditor name, and writes it to a file.
    /// </summary>
    static void Main()
    {
        // Build full paths for the input image and output text file.
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "qr_swissbank.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "swissbank_name.txt");

        // Verify that the QR image exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the BarCodeReader for QR decoding.
        using (var reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            // Iterate through all detected barcodes (there should be only one QR code).
            foreach (var result in reader.ReadBarCodes())
            {
                // Parse the complex Swiss QR code text into a strongly‑typed object.
                SwissQRCodetext swissResult = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                if (swissResult == null)
                {
                    // If parsing fails, continue to the next result (if any).
                    continue;
                }

                // Extract the creditor's name, handling possible null references.
                string creditorName = swissResult.Bill.Creditor?.Name ?? string.Empty;

                try
                {
                    // Write the creditor name to the output file using UTF‑8 encoding.
                    File.WriteAllText(outputPath, creditorName, Encoding.UTF8);
                    Console.WriteLine($"Creditor name written to {outputPath}");
                }
                catch (Exception ex)
                {
                    // Report any I/O errors that occur during file writing.
                    Console.WriteLine($"Failed to write output file: {ex.Message}");
                }

                // Since we only need the first valid QR code, exit the loop.
                break;
            }
        }
    }
}