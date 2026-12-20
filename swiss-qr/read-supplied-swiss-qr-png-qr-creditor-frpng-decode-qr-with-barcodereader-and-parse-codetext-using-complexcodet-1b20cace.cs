// Title: Decode Swiss QR Code and extract creditor country code
// Description: Demonstrates reading a Swiss QR code image, decoding it with Aspose.BarCode, parsing the complex code text, and saving the creditor's country code to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode decoding and complex code text parsing category. It showcases the use of BarCodeReader for QR decoding, ComplexCodetextReader for Swiss QR parsing, and standard file I/O. Developers working with payment QR codes, especially Swiss QR invoices, can use this pattern to extract structured data from scanned images.
// Prompt: Read a supplied Swiss QR PNG qr_creditor_fr.png, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write Bill.Creditor.CountryCode to creditor_country.txt.
// Tags: qr, swiss-qr, barcode decoding, file output, aspose.barcode, complexcodetextreader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that reads a Swiss QR code image, decodes it,
/// extracts the creditor's country code, and writes the result to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input and output file paths.
        string inputFile = "qr_creditor_fr.png";
        string outputFile = "creditor_country.txt";

        // Verify that the input image exists before proceeding.
        if (!File.Exists(inputFile))
        {
            Console.WriteLine($"Input file not found: {inputFile}");
            return;
        }

        // Set the decode type to QR, as we are processing a QR code image.
        BaseDecodeType decodeType = DecodeType.QR;

        // Initialize the BarCodeReader with the image file and decode type.
        using (BarCodeReader reader = new BarCodeReader(inputFile, decodeType))
        {
            // Read all barcodes found in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Iterate through each detected barcode result.
            foreach (BarCodeResult result in results)
            {
                // Attempt to parse the result's CodeText as a Swiss QR code.
                SwissQRCodetext swissResult = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);

                // Ensure the parsed result contains the expected Bill and Creditor information.
                if (swissResult != null && swissResult.Bill != null && swissResult.Bill.Creditor != null)
                {
                    // Retrieve the creditor's country code, defaulting to an empty string if null.
                    string countryCode = swissResult.Bill.Creditor.CountryCode ?? string.Empty;

                    try
                    {
                        // Write the country code to the specified output file.
                        File.WriteAllText(outputFile, countryCode);
                        Console.WriteLine($"Creditor country code written to {outputFile}");
                    }
                    catch (Exception ex)
                    {
                        // Report any I/O errors encountered while writing the file.
                        Console.WriteLine($"Failed to write output file: {ex.Message}");
                    }

                    // Exit after successfully processing the first valid Swiss QR code.
                    return;
                }
            }
        }

        // Inform the user if no valid Swiss QR code data was found in the image.
        Console.WriteLine("No Swiss QR Code data found in the image.");
    }
}