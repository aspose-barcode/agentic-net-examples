// Title: Decode Swiss QR Code and extract creditor town
// Description: This example reads a Swiss QR code PNG file, decodes the QR barcode, parses the complex codetext, and writes the creditor's town information to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode reading and complex barcode parsing for Swiss QR payment codes. It uses BarCodeReader to detect QR symbols, DecodeType.QR for decoding, and ComplexCodetextReader to interpret the structured data. Developers working with payment QR codes, invoice automation, or financial data extraction commonly need to read, parse, and store specific fields from complex barcode formats.
// Prompt: Read a supplied Swiss QR PNG qr_bern.png, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write Bill.Creditor.Town to bern_town.txt.
// Tags: qr, swiss, barcode, decoding, complexcodetext, aspose.barcode, file-io

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that decodes a Swiss QR code, extracts the creditor's town,
/// and writes it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input image and output text file paths.
        string imagePath = "qr_bern.png";
        string outputPath = "bern_town.txt";

        // Verify that the QR image file exists before proceeding.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Ensure console can display Unicode characters (e.g., town names with accents).
        Console.OutputEncoding = Encoding.Unicode;

        // Initialize the barcode reader for QR codes using the specified image.
        using (var reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            // Attempt to read all barcodes present in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit.
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Process each detected barcode result.
            foreach (BarCodeResult result in results)
            {
                // Try to parse the complex Swiss QR codetext.
                SwissQRCodetext swissResult = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                if (swissResult == null)
                    continue; // Not a valid Swiss QR code; move to next result.

                // Retrieve the creditor's town from the parsed data.
                string town = swissResult.Bill?.Creditor?.Town;
                if (!string.IsNullOrEmpty(town))
                {
                    try
                    {
                        // Write the town name to the output file.
                        File.WriteAllText(outputPath, town);
                        Console.WriteLine($"Creditor town written to {outputPath}: {town}");
                    }
                    catch (Exception ex)
                    {
                        // Report any file I/O errors.
                        Console.WriteLine($"Failed to write output file: {ex.Message}");
                    }

                    // Town successfully written; no need to process further results.
                    break;
                }
            }
        }
    }
}