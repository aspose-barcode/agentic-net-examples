// Title: Decode Swiss QR Code and extract bill reference
// Description: This example reads a Swiss QR code image (PNG), decodes it with Aspose.BarCode's BarCodeReader, parses the complex codetext to obtain the payment bill's reference, and writes that reference to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition and complex barcode parsing, focusing on QR symbology used in Swiss payment standards. It showcases the BarCodeReader, DecodeType, BarCodeResult, and ComplexCodetextReader classes for extracting structured data from QR codes, a common requirement for financial and invoicing applications. Developers can use this pattern to process QR‑based payment slips, validate data, and generate reports.
// Prompt: Read a supplied Swiss QR PNG qr_ref.png, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write Bill.Reference to ref_report.txt.
// Tags: qr, swiss, barcode, decoding, aspose.barcode, complexcodetext, file-io

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Program that decodes a Swiss QR code image and extracts the bill reference.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads qr_ref.png, decodes the QR, extracts the reference, and writes it to ref_report.txt.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths
        string inputPath = "qr_ref.png";
        string outputPath = "ref_report.txt";

        // Verify the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Ensure console can display Unicode characters (e.g., for Swiss characters)
        Console.OutputEncoding = Encoding.Unicode;

        // Initialize BarCodeReader for QR decoding
        using (var reader = new BarCodeReader(inputPath, DecodeType.QR))
        {
            // Read all barcodes found in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Check if any barcode was detected
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            string reference = null;

            // Iterate through detected barcodes and try to decode Swiss QR specific data
            foreach (BarCodeResult result in results)
            {
                // Parse the complex codetext of a Swiss QR code
                SwissQRCodetext swissResult = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                if (swissResult != null && swissResult.Bill != null)
                {
                    // Extract the reference from the bill section
                    reference = swissResult.Bill.Reference;
                    break; // Reference found; exit loop
                }
            }

            // If reference could not be extracted, report and exit
            if (reference == null)
            {
                Console.WriteLine("Failed to decode Swiss QR code or reference not found.");
                return;
            }

            // Write the extracted reference to the output file
            try
            {
                File.WriteAllText(outputPath, reference);
                Console.WriteLine($"Reference written to {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing report: {ex.Message}");
            }
        }
    }
}