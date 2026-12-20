// Title: Decode Swiss QR Code and extract creditor street address
// Description: This example reads a Swiss QR code PNG file, decodes it using Aspose.BarCode's BarCodeReader, parses the complex code text with ComplexCodetextReader, and writes the creditor's street information to a text file.
// Category-Description: Demonstrates Aspose.BarCode QR decoding and complex Swiss QR code parsing. It showcases the BarCodeReader, DecodeType.QR, and ComplexCodetextReader classes, which are commonly used for processing payment QR codes, extracting structured data such as billing details, and integrating barcode data into business workflows. Developers working with financial QR standards often need to read, validate, and persist specific fields from the decoded payload.
// Prompt: Read a supplied Swiss QR PNG qr_bahnhof.png, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write Bill.Creditor.Street to street_report.txt.
// Tags: qr, swiss, barcode, decode, complexcodetext, aspnet, file-io

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates reading a Swiss QR code image, decoding it, extracting the creditor's street address, and saving it to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs image loading, barcode decoding, Swiss QR parsing, and file output.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Determine the full path of the input QR image.
        string imageFile = Path.Combine(Directory.GetCurrentDirectory(), "qr_bahnhof.png");

        // Verify that the image file exists before proceeding.
        if (!File.Exists(imageFile))
        {
            Console.WriteLine($"File not found: {imageFile}");
            return;
        }

        // Define the output text file path where the street will be written.
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "street_report.txt");

        // Initialize the barcode reader for QR codes using the specified image.
        using (var reader = new BarCodeReader(imageFile, DecodeType.QR))
        {
            // Read all barcodes found in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Process each detected barcode result.
            foreach (BarCodeResult result in results)
            {
                // Attempt to decode the complex Swiss QR code text.
                SwissQRCodetext swissResult = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);

                // Ensure the decoded result contains the required billing information.
                if (swissResult == null || swissResult.Bill == null || swissResult.Bill.Creditor == null)
                {
                    continue;
                }

                // Extract the creditor's street, defaulting to an empty string if null.
                string street = swissResult.Bill.Creditor.Street ?? string.Empty;

                // Write the street information to the output file (overwrites any existing content).
                File.WriteAllText(outputFile, street);

                // Inform the user that the operation succeeded.
                Console.WriteLine($"Creditor street written to {outputFile}");

                // Exit after processing the first valid QR code.
                break;
            }
        }
    }
}