// Title: Decode Swiss QR Code and write creditor name to file
// Description: This example reads a Swiss QR code PNG image, decodes the QR barcode using Aspose.BarCode's BarCodeReader, parses the complex codetext with ComplexCodetextReader, and saves the creditor's name from the embedded bill to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition and complex barcode parsing, focusing on QR symbology and Swiss payment QR codes. It showcases the use of BarCodeReader, DecodeType, BarCodeResult, and ComplexCodetextReader to extract structured payment information, a common requirement for financial applications handling Swiss QR invoices.
// Prompt: Read a supplied Swiss QR PNG qr_acme.png, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write Bill.Creditor.Name to acme_name.txt.
// Tags: qr, swiss, barcode, decode, complexcodetext, aspose.barcode, file-io

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates reading a Swiss QR code image, extracting the creditor name, and writing it to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode reading, parsing, and file output.
    /// </summary>
    static void Main()
    {
        // Ensure console can display Unicode characters
        Console.OutputEncoding = Encoding.Unicode;

        // Paths for input image and output text file
        string imagePath = "qr_acme.png";
        string outputPath = "acme_name.txt";

        // Verify that the input image exists
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize BarCodeReader for QR codes
        using (var reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            // Read all barcodes found in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Check if any barcode was detected
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            string creditorName = null;

            // Iterate through detected barcodes to find a Swiss QR code
            foreach (BarCodeResult result in results)
            {
                // Attempt to parse the complex Swiss QR codetext
                SwissQRCodetext swissResult = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                if (swissResult == null)
                {
                    continue; // Not a Swiss QR code, skip
                }

                // Extract creditor name if present
                if (swissResult.Bill?.Creditor?.Name != null)
                {
                    creditorName = swissResult.Bill.Creditor.Name;
                    break; // Name found, exit loop
                }
            }

            // Write the creditor name to the output file if it was found
            if (creditorName != null)
            {
                File.WriteAllText(outputPath, creditorName);
                Console.WriteLine($"Creditor name written to {outputPath}");
            }
            else
            {
                Console.WriteLine("Creditor name not found in the QR code.");
            }
        }
    }
}