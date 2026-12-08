// Title: Decode Swiss QR Code from PNG and generate a text report
// Description: Demonstrates reading a Swiss QR code image, decoding it with Aspose.BarCode.BarCodeReader, parsing the complex code text, and writing bill details to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on QR code decoding and complex code text parsing. It showcases the use of BarCodeReader with DecodeType.QR and ComplexCodetextReader.TryDecodeSwissQR to extract structured payment information. Developers working with Swiss QR payment standards often need to read QR images, interpret the embedded bill data, and generate reports or integrate the data into financial workflows.
// Prompt: Read a supplied Swiss QR PNG qr_99eur.png, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write Bill fields to report_99eur.txt.
// Tags: swiss qr, barcode decoding, qr code, aspose.barcode, complexcodetextreader, file output

using System;
using System.IO;
using System.Text;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates decoding a Swiss QR code image and writing bill details to a text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Reads the QR image, decodes it, extracts bill data, and writes a report.
    /// </summary>
    static void Main()
    {
        // Ensure Unicode characters are displayed correctly in the console output.
        Console.OutputEncoding = Encoding.Unicode;

        // Define input image path and output report file path.
        string inputPath = "qr_99eur.png";
        string reportPath = "report_99eur.txt";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Initialize the barcode reader for QR codes using the specified image file.
            using (var reader = new BarCodeReader(inputPath, DecodeType.QR))
            {
                // Attempt to read all barcodes present in the image.
                var results = reader.ReadBarCodes();

                // If no barcodes were detected, inform the user and exit.
                if (results.Length == 0)
                {
                    Console.WriteLine("No barcode detected.");
                    return;
                }

                // Use a StringBuilder to accumulate the report content.
                var sb = new StringBuilder();

                // Process each detected barcode result.
                foreach (var result in results)
                {
                    // Try to decode the complex Swiss QR code text into a structured object.
                    var swissResult = Aspose.BarCode.ComplexBarcode.ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                    if (swissResult == null)
                        continue; // Skip if decoding failed or the result is not a Swiss QR code.

                    // Extract the Bill information from the decoded result.
                    var bill = swissResult.Bill;

                    // Append each relevant field to the report.
                    sb.AppendLine($"Version:{bill.Version}");
                    sb.AppendLine($"Account:{bill.Account}");
                    sb.AppendLine($"Amount:{bill.Amount}");
                    sb.AppendLine($"Currency:{bill.Currency}");
                    sb.AppendLine($"Reference:{bill.Reference}");
                    sb.AppendLine($"Creditor:{bill.Creditor?.Name}");
                    sb.AppendLine($"Debtor:{bill.Debtor?.Name}");
                }

                // If any bill data was collected, write it to the output file.
                if (sb.Length > 0)
                {
                    File.WriteAllText(reportPath, sb.ToString());
                    Console.WriteLine($"Report written to {reportPath}");
                }
                else
                {
                    Console.WriteLine("No Swiss QR Code data decoded.");
                }
            }
        }
        catch (Exception ex)
        {
            // Output any unexpected errors that occur during processing.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}