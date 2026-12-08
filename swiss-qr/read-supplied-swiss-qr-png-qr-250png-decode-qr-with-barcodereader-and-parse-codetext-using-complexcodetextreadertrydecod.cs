// Title: Decode Swiss QR Code from PNG and generate a text report
// Description: Demonstrates reading a Swiss QR code image, decoding it with Aspose.BarCode, parsing the complex code text, and writing bill details to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode decoding and complex code text parsing category. It showcases the use of BarCodeReader for QR decoding, ComplexCodetextReader for Swiss QR parsing, and standard file I/O to produce a report. Developers working with payment QR codes or other complex barcode formats can use this pattern to extract structured data.
// Prompt: Read a supplied Swiss QR PNG qr_250.png, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write Bill fields to report_250.txt.
// Tags: qr, swissqr, barcode, decoding, textfile, aspose.barcode

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that reads a Swiss QR code image, decodes it, extracts bill information,
/// and writes the details to a text report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Ensure Unicode characters are displayed correctly in the console.
        Console.OutputEncoding = Encoding.Unicode;

        // Define input PNG file containing the Swiss QR code and output report file.
        string inputFile = "qr_250.png";
        string reportFile = "report_250.txt";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputFile))
        {
            Console.WriteLine($"Input file not found: {inputFile}");
            return;
        }

        // StringBuilder will accumulate the report content.
        var sb = new StringBuilder();

        // Specify that we want to decode QR codes.
        BaseDecodeType decodeType = DecodeType.QR;

        // Create a BarCodeReader for the input file with the specified decode type.
        using (var reader = new BarCodeReader(inputFile, decodeType))
        {
            // Iterate over all detected barcodes in the image.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Attempt to parse the Swiss QR code text into a structured object.
                SwissQRCodetext swissResult = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                if (swissResult == null)
                    continue; // Skip if parsing failed.

                // Append each bill field to the report.
                sb.AppendLine($"Version: {swissResult.Bill.Version}");
                sb.AppendLine($"Account: {swissResult.Bill.Account}");
                sb.AppendLine($"Amount: {swissResult.Bill.Amount}");
                sb.AppendLine($"Currency: {swissResult.Bill.Currency}");
                sb.AppendLine($"Reference: {swissResult.Bill.Reference}");
                sb.AppendLine($"Creditor: {swissResult.Bill.Creditor.Name}");
                sb.AppendLine($"Debtor: {swissResult.Bill.Debtor.Name}");
                sb.AppendLine(); // Blank line between entries.
            }
        }

        // Write the accumulated report to the output file, handling any I/O errors.
        try
        {
            File.WriteAllText(reportFile, sb.ToString());
            Console.WriteLine($"Report written to {reportFile}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write report: {ex.Message}");
        }
    }
}