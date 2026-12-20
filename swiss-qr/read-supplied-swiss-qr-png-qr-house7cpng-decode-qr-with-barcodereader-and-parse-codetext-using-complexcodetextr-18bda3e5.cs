// Title: Decode Swiss QR code and extract creditor house number
// Description: Demonstrates reading a Swiss QR code image, decoding it with Aspose.BarCode, parsing the complex code text, and saving the creditor's house number to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition and complex barcode parsing category. It shows how to use BarCodeReader with DecodeType.QR, and ComplexCodetextReader.TryDecodeSwissQR to interpret Swiss QR payment codes. Developers working with payment QR codes often need to extract specific fields such as creditor address components; this snippet illustrates the typical workflow for extracting and persisting such data.
// Prompt: Read a supplied Swiss QR PNG qr_house7c.png, decode QR with BarCodeReader and parse CodeText using ComplexCodetextReader.TryDecodeSwissQR, write Bill.Creditor.HouseNo to house_no.txt.
// Tags: swiss qr, barcode recognition, complex barcode, decode, aspose.barcode, complexcodetextreader, file output

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates decoding a Swiss QR code image and extracting the creditor's house number.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the QR image, decodes it, extracts the house number, and writes it to a file.
    /// </summary>
    static void Main()
    {
        // Define input image and output text file paths
        const string imageFile = "qr_house7c.png";
        const string outputFile = "house_no.txt";

        // Verify that the image file exists before proceeding
        if (!File.Exists(imageFile))
        {
            Console.WriteLine($"Image file not found: {imageFile}");
            return;
        }

        // Set the decode type to QR for the BarCodeReader
        BaseDecodeType decodeType = DecodeType.QR;

        // Initialize the BarCodeReader with the image file and decode type
        using (BarCodeReader reader = new BarCodeReader(imageFile, decodeType))
        {
            // Iterate through all detected barcodes in the image
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Attempt to parse the CodeText as a Swiss QR code
                SwissQRCodetext swissResult = ComplexCodetextReader.TryDecodeSwissQR(result.CodeText);
                if (swissResult == null)
                    continue; // Not a Swiss QR code, continue to next result

                // Retrieve the creditor's house number from the parsed result
                string houseNo = swissResult.Bill?.Creditor?.HouseNo;
                if (!string.IsNullOrEmpty(houseNo))
                {
                    try
                    {
                        // Write the house number to the output file
                        File.WriteAllText(outputFile, houseNo);
                        Console.WriteLine($"House number written to {outputFile}: {houseNo}");
                    }
                    catch (Exception ex)
                    {
                        // Report any errors that occur during file write
                        Console.WriteLine($"Failed to write house number: {ex.Message}");
                    }
                    return; // Exit after successfully writing the house number
                }
            }
        }

        // Inform the user if no suitable Swiss QR code with a house number was found
        Console.WriteLine("No Swiss QR code with creditor house number found.");
    }
}