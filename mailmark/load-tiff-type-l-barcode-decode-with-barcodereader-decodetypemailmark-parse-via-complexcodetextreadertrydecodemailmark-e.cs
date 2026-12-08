// Title: Decode Mailmark barcode from TIFF and save Format value
// Description: Demonstrates loading a TIFF Type L image containing a Mailmark barcode, decoding it with BarCodeReader, parsing the complex codetext, extracting the Format property, and writing the result to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on Mailmark (postal) symbology. It showcases the use of BarCodeReader with DecodeType.Mailmark and ComplexCodetextReader to interpret complex codetext structures. Developers working with postal barcodes often need to extract specific fields such as Format, Service, and Routing information, and this pattern illustrates a typical workflow for those scenarios.
// Prompt: Load TIFF Type L barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, extract Format property, and write to text file.
// Tags: mailmark, barcode, decode, tiff, format, aspose.barcode, complexcodetextreader, barcodereader

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that reads a Mailmark barcode from a TIFF image,
/// extracts the Format field, and writes it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string imagePath = "mailmark.tif";
        string outputPath = "mailmark_format.txt";

        // Verify that the input image exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Specify that we want to decode Mailmark barcodes
        BaseDecodeType decodeType = DecodeType.Mailmark;

        // Initialize the barcode reader with the image path and decode type
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            // Read all detected barcodes (should be only one Mailmark)
            BarCodeResult[] results = reader.ReadBarCodes();

            // Ensure at least one barcode was found
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No Mailmark barcode detected.");
                return;
            }

            // Take the first result and attempt to parse its complex codetext
            BarCodeResult result = results[0];
            MailmarkCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark(result.CodeText);

            // Verify that the complex codetext was successfully decoded
            if (mailmark == null)
            {
                Console.WriteLine("Failed to decode Mailmark codetext.");
                return;
            }

            // Extract the Format property and write it to the output file
            string formatValue = mailmark.Format.ToString();
            File.WriteAllText(outputPath, formatValue);
            Console.WriteLine($"Mailmark Format value written to {outputPath}");
        }
    }
}