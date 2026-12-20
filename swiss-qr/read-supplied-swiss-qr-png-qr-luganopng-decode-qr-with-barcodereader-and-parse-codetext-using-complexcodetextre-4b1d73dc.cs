// Title: Decode Swiss QR Code and extract creditor town
// Description: This example reads a Swiss QR code PNG file, decodes the QR symbol using Aspose.BarCode's BarCodeReader, parses the complex code text to obtain payment information, and writes the creditor's town to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition and complex code text parsing for Swiss QR payment codes. It showcases the use of BarCodeReader, DecodeType.QR, and ComplexCodetextReader.TryDecodeSwissQR to extract structured data from QR codes, a common requirement in financial and invoicing applications. Developers looking for examples on reading QR codes and handling Swiss payment data will find this pattern useful.
// Prompt: Read a supplied Swiss QR PNG qr_lugano.png, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write Bill.Creditor.Town to lugano_town.txt.
// Tags: qr, swiss, barcode, decode, complexcodetextreader, aspose.barcode, file-io

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates decoding a Swiss QR code and extracting the creditor's town.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the QR image, decodes it, parses the complex code text, and writes the town to a file.
    /// </summary>
    static void Main()
    {
        // Ensure Unicode output for console messages.
        Console.OutputEncoding = Encoding.Unicode;

        // Input QR image and output text file paths.
        string imagePath = "qr_lugano.png";
        string outputPath = "lugano_town.txt";

        // Verify that the image file exists before proceeding.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        string town = null;

        // Open the image with BarCodeReader configured for QR decoding.
        using (var reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            // Read all barcodes found in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Iterate through each detected barcode.
            foreach (BarCodeResult result in results)
            {
                // Attempt to parse the complex Swiss QR code text.
                var swissResult = Aspose.BarCode.ComplexBarcode.ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);

                // If parsing succeeded and creditor information is present, capture the town.
                if (swissResult != null && swissResult.Bill?.Creditor != null)
                {
                    town = swissResult.Bill.Creditor.Town;
                    break; // Town found; no need to process further results.
                }
            }
        }

        // Write the extracted town to the output file if it was found.
        if (town != null)
        {
            File.WriteAllText(outputPath, town);
            Console.WriteLine($"Creditor town written to {outputPath}");
        }
        else
        {
            Console.WriteLine("Creditor town could not be extracted from the QR code.");
        }
    }
}