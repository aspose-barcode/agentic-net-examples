// Title: Decode Swiss QR Code and extract debtor country code
// Description: Demonstrates reading a Swiss QR code PNG, decoding it with BarCodeReader, parsing the complex code text, and writing the debtor's country code to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading and complex barcode parsing category. It showcases the use of BarCodeReader for QR decoding, ComplexCodetextReader for interpreting Swiss QR payment codes, and typical file I/O to persist extracted data. Developers working with payment QR codes, especially Swiss QR invoices, often need to extract structured information such as debtor details using these APIs.
// Prompt: Read a supplied Swiss QR PNG qr_debtor_de.png, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write Bill.Debtor.CountryCode to debtor_country.txt.
// Tags: swiss qr, barcode decoding, file output, aspose.barcode, complexcodetextreader, qr, decode, write file

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that reads a Swiss QR code image, extracts the debtor's country code,
/// and writes it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input PNG file path and output text file path.
        string inputFile = Path.Combine(Directory.GetCurrentDirectory(), "qr_debtor_de.png");
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "debtor_country.txt");

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputFile))
        {
            Console.WriteLine($"Input file not found: {inputFile}");
            return;
        }

        // Set the decode type to QR for the BarCodeReader.
        BaseDecodeType decodeType = DecodeType.QR;

        // Initialize the barcode reader with the input file and decode type.
        using (BarCodeReader reader = new BarCodeReader(inputFile, decodeType))
        {
            // Iterate through all detected barcodes in the image.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Attempt to parse the result's CodeText as a Swiss QR code.
                SwissQRCodetext swissResult = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                if (swissResult == null)
                    continue; // Not a Swiss QR code; move to the next result.

                // Retrieve the debtor's country code from the parsed structure.
                string countryCode = swissResult.Bill?.Debtor?.CountryCode;
                if (!string.IsNullOrEmpty(countryCode))
                {
                    try
                    {
                        // Write the country code to the output file.
                        File.WriteAllText(outputFile, countryCode);
                        Console.WriteLine($"Debtor country code written to {outputFile}");
                    }
                    catch (Exception ex)
                    {
                        // Handle any I/O errors that may occur during file writing.
                        Console.WriteLine($"Failed to write output file: {ex.Message}");
                    }
                    return; // Exit after successfully writing the country code.
                }
            }
        }

        // Inform the user if no suitable Swiss QR code with debtor information was found.
        Console.WriteLine("No Swiss QR Code with debtor information found.");
    }
}