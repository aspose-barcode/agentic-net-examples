// Title: Decode Mailmark Type C barcode from JPEG and save format value
// Description: Demonstrates loading a JPEG image containing a Mailmark Type C barcode, decoding it with BarCodeReader, parsing the codetext using ComplexCodetextReader, extracting the Format property, and writing the result to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on Mailmark symbology handling. It showcases the use of BarCodeReader with DecodeType.Mailmark, ComplexCodetextReader for detailed Mailmark parsing, and typical file I/O for persisting results. Developers working with postal barcodes can reference this pattern for extracting specific Mailmark fields such as format, service ID, or routing information.
// Prompt: Load JPEG Type C barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, extract Format property, and write to text file.
// Tags: mailmark, barcode, decoding, jpeg, format extraction, aspose.barcode, file output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates decoding a Mailmark Type C barcode from a JPEG image and writing its format identifier to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs image validation, barcode reading, codetext parsing, and result output.
    /// </summary>
    static void Main()
    {
        // Path to the input JPEG image containing the Mailmark Type C barcode.
        string imagePath = "mailmark_type_c.jpg";

        // Path where the extracted Mailmark format value will be saved.
        string outputPath = "MailmarkFormat.txt";

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for Mailmark decoding.
        using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            // Read all Mailmark barcodes found in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Ensure at least one barcode was detected.
            if (results.Length == 0)
            {
                Console.WriteLine("No Mailmark barcode detected.");
                return;
            }

            // Use the first detected barcode result.
            BarCodeResult result = results[0];

            // Parse the codetext into a MailmarkCodetext object to access structured fields.
            MailmarkCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark(result.CodeText);
            if (mailmark == null)
            {
                Console.WriteLine("Failed to parse Mailmark codetext.");
                return;
            }

            // Extract the Format property, which identifies the Mailmark format version.
            int format = mailmark.Format;

            // Write the format value to the specified text file.
            File.WriteAllText(outputPath, format.ToString());

            Console.WriteLine($"Mailmark Format ({format}) written to {outputPath}");
        }
    }
}