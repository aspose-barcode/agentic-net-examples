// Title: Decode Swiss QR Code and extract creditor town and postal code
// Description: This example reads a Swiss QR code PNG, decodes it using Aspose.BarCode's BarCodeReader, parses the complex code text, and writes the creditor's town and postal code to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition and complex code text parsing for Swiss QR payment codes. It showcases the BarCodeReader, DecodeType, and ComplexCodetextReader classes, typical for financial applications that need to extract payment details from QR codes. Developers often use these APIs to automate processing of Swiss QR invoices and generate reports.
// Prompt: Read a supplied Swiss QR PNG qr_zurich.png, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write Bill.Creditor.Town and PostalCode to zurich_info.txt.
// Tags: qr, swiss, barcode, decode, complexcodetextreader, file-io, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that decodes a Swiss QR code image, extracts the creditor's town and postal code,
/// and writes the information to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        string inputPath = "qr_zurich.png";
        string outputPath = "zurich_info.txt";

        // Verify that the input image exists
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Set the barcode type to QR for decoding
        BaseDecodeType decodeType = DecodeType.QR;

        // Initialize the barcode reader with the image and decode type
        using (var reader = new BarCodeReader(inputPath, decodeType))
        {
            // Read all barcodes found in the image
            var results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Process each detected barcode (expecting only one Swiss QR)
            foreach (var result in results)
            {
                // Attempt to parse the complex Swiss QR code text
                var swissResult = Aspose.BarCode.ComplexBarcode.ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                if (swissResult == null)
                    continue; // Not a valid Swiss QR, continue to next result

                // Extract the creditor's town and postal code from the parsed data
                string town = swissResult.Bill.Creditor.Town;
                string postalCode = swissResult.Bill.Creditor.PostalCode;

                // Prepare the content to be written to the output file
                string content = $"Town:{town}{Environment.NewLine}PostalCode:{postalCode}";

                // Write the extracted information to the specified text file
                try
                {
                    File.WriteAllText(outputPath, content);
                    Console.WriteLine($"Info written to {outputPath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to write output: {ex.Message}");
                }

                // Since the required data has been obtained, exit the loop
                break;
            }
        }
    }
}