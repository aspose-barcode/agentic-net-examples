// Title: Decode Swiss QR Code and write creditor name to file
// Description: This example reads a Swiss QR code PNG image, decodes it using Aspose.BarCode's BarCodeReader, parses the complex codetext with ComplexCodetextReader, and saves the creditor's name to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition for QR symbology, specifically handling Swiss QR payment codes. It showcases the use of BarCodeReader for image decoding and ComplexCodetextReader for parsing structured payment data, common tasks for developers integrating payment QR processing, invoice automation, or financial data extraction.
// Prompt: Read a supplied Swiss QR PNG qr_global.png, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write Bill.Creditor.Name to global_name.txt.
// Tags: swiss qr, barcode decoding, file output, aspose.barcode, complexcodetextreader, qr, payment

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates decoding a Swiss QR code and extracting the creditor's name.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the QR image, decodes it, parses the Swiss QR payload, and writes the creditor name to a file.
    /// </summary>
    static void Main()
    {
        // Ensure Unicode output for console messages
        Console.OutputEncoding = Encoding.Unicode;

        // Input image containing the Swiss QR code and output text file path
        string imagePath = "qr_global.png";
        string outputPath = "global_name.txt";

        // Verify that the image file exists before attempting to read
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for QR codes
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            // Read all barcodes found in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Process each detected barcode (expecting only one Swiss QR)
            foreach (BarCodeResult result in results)
            {
                // Attempt to parse the complex Swiss QR codetext
                SwissQRCodetext swissResult = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                if (swissResult == null)
                    continue; // Not a Swiss QR payload, skip

                // Extract creditor name, handling possible nulls
                string creditorName = swissResult.Bill.Creditor?.Name ?? string.Empty;

                // Write the creditor name to the output file
                try
                {
                    File.WriteAllText(outputPath, creditorName);
                    Console.WriteLine($"Creditor name written to {outputPath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to write output file: {ex.Message}");
                }

                // Creditor name obtained; no need to process further barcodes
                break;
            }
        }
    }
}