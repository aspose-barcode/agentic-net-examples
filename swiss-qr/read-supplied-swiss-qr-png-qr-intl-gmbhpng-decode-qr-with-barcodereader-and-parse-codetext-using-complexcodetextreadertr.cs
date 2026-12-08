// Title: Decode Swiss QR Code and extract creditor name
// Description: This example reads a Swiss QR code PNG file, decodes it using Aspose.BarCode's BarCodeReader, parses the complex code text with ComplexCodetextReader, and writes the creditor's name from the embedded bill to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition and complex barcode parsing for Swiss QR payment codes. It showcases the BarCodeReader, DecodeType, and ComplexCodetextReader classes, common in financial applications where developers need to extract payment details such as creditor information from QR codes. This pattern is useful for automating invoice processing, payment verification, and data extraction workflows.
// Prompt: Read a supplied Swiss QR PNG qr_intl_gmbh.png, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write Bill.Creditor.Name to intl_name.txt.
// Tags: swiss qr, barcode decoding, aspose.barcode, complexcodetextreader, file output, payment processing

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Program demonstrating decoding of a Swiss QR code and extracting the creditor's name.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the QR image, decodes it, extracts the creditor name, and writes it to a file.
    /// </summary>
    static void Main(string[] args)
    {
        // Ensure Unicode output for console messages
        Console.OutputEncoding = Encoding.Unicode;

        // Path to the QR code image
        string imagePath = "qr_intl_gmbh.png";

        // Verify the image file exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        // Specify that we are decoding a QR code
        BaseDecodeType decodeType = DecodeType.QR;

        // Create a reader for the image with the specified decode type
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            // Iterate through all detected barcodes (there should be only one QR)
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Attempt to parse the complex Swiss QR code text
                SwissQRCodetext swissResult = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                if (swissResult == null) continue; // Not a valid Swiss QR code

                // Retrieve the creditor's name from the parsed bill
                string creditorName = swissResult.Bill?.Creditor?.Name;
                if (string.IsNullOrEmpty(creditorName)) continue; // No name found

                // Build the output file path in the current directory
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "intl_name.txt");

                // Write the creditor name to the file
                File.WriteAllText(outputPath, creditorName);
                Console.WriteLine($"Creditor name written to {outputPath}");

                // Stop after processing the first valid QR code
                break;
            }
        }
    }
}