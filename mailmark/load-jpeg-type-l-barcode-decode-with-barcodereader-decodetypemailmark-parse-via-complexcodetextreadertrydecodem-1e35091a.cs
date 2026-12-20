// Title: Extract Mailmark ItemID from JPEG barcode and save to text file
// Description: Demonstrates loading a JPEG Type L Mailmark barcode, decoding it with BarCodeReader, parsing the complex codetext, and writing the extracted ItemID to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition and complex codetext parsing category. It showcases the use of BarCodeReader with DecodeType.Mailmark, ComplexCodetextReader, and MailmarkCodetext to extract structured data from Mailmark symbology, a common requirement in postal and logistics applications where developers need to read and process Mailmark barcodes programmatically.
// Prompt: Load JPEG Type L barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, extract ItemID, and save to text file.
// Tags: mailmark, barcode, decode, complexcodetext, itemid, textfile, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that reads a Mailmark barcode from a JPEG image,
/// extracts the ItemID from its complex codetext, and saves it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Path to the input JPEG image containing the Mailmark barcode.
        string imagePath = "Mailmark4State.jpg";

        // Path where the extracted ItemID will be saved.
        string outputPath = "ItemID.txt";

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for Mailmark decoding.
        using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            // Read all barcodes found in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Ensure at least one barcode was detected.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Retrieve the raw codetext from the first detected barcode.
            string codeText = results[0].CodeText;

            // Parse the complex Mailmark codetext to obtain structured data.
            MailmarkCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark(codeText);
            if (mailmark == null)
            {
                Console.WriteLine("Failed to decode Mailmark codetext.");
                return;
            }

            // Extract the ItemID and convert it to string.
            string itemId = mailmark.ItemID.ToString();

            // Write the ItemID to the specified output text file.
            File.WriteAllText(outputPath, itemId);
            Console.WriteLine($"ItemID extracted and saved to {outputPath}");
        }
    }
}