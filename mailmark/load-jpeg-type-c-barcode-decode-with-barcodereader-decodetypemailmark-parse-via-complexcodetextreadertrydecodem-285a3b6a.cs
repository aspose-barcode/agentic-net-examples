// Title: Decode Mailmark Type C barcode from JPEG and extract ItemID
// Description: Demonstrates loading a JPEG image containing a Mailmark Type C barcode, decoding it with BarCodeReader, parsing the complex codetext, and saving the extracted ItemID to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on Mailmark symbology handling. It showcases the use of BarCodeReader with DecodeType.Mailmark, ComplexCodetextReader for parsing, and typical file I/O for persisting results. Developers working with postal barcodes or complex barcode formats can reference this pattern for extracting specific data fields.
// Prompt: Load JPEG Type C barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, extract ItemID, and save to text file.
// Tags: mailmark, barcode, decoding, complexcodetext, itemid, file-output, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates decoding a Mailmark Type C barcode from an image and extracting the ItemID.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the image, reads the barcode, parses the Mailmark codetext, and writes the ItemID to a file.
    /// </summary>
    static void Main(string[] args)
    {
        // Path to the input JPEG image containing the Mailmark Type C barcode.
        string imagePath = "mailmark_typec.jpg";

        // Path where the extracted ItemID will be saved.
        string outputPath = "ItemID.txt";

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Configure the reader to decode only Mailmark barcodes.
        BaseDecodeType decodeType = DecodeType.Mailmark;

        // Initialize the BarCodeReader with the image path and specified decode type.
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            // Attempt to read barcodes from the image.
            var results = reader.ReadBarCodes();

            // Check if any barcode was detected.
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Retrieve the raw codetext from the first detected barcode.
            var codeText = results[0].CodeText;

            // Parse the Mailmark codetext into a strongly‑typed object.
            MailmarkCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark(codeText);
            if (mailmark == null)
            {
                Console.WriteLine("Failed to decode Mailmark codetext.");
                return;
            }

            // Extract the ItemID value and convert it to a string.
            string itemId = mailmark.ItemID.ToString();

            // Write the ItemID to the specified output file.
            File.WriteAllText(outputPath, itemId);
            Console.WriteLine($"ItemID saved to {outputPath}");
        }
    }
}