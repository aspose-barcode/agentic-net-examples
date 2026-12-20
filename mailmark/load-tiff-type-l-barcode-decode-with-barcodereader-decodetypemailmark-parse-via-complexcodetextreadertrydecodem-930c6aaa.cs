// Title: Load TIFF Type L Mailmark barcode, decode and extract ItemID
// Description: Demonstrates generating a Mailmark Type L barcode, saving it as a TIFF image, reading it with BarCodeReader, parsing the complex codetext, and writing the extracted ItemID to a text file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, focusing on ComplexBarcode operations. It showcases the use of ComplexBarcodeGenerator to create a Mailmark barcode, BarCodeReader with DecodeType.Mailmark to read it, and ComplexCodetextReader to parse the codetext. Developers working with postal barcodes, mail sorting, or any scenario requiring extraction of embedded data from complex symbologies will find this pattern useful.
// Prompt: Load TIFF Type L barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, extract ItemID, and save to text file.
// Tags: mailmark, barcode, tiff, decode, complexcodetext, itemid, aspose.barcode, generation, recognition, c#

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates a Mailmark Type L barcode, reads it back,
/// extracts the ItemID from the complex codetext, and writes the value to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, decoding, and output.
    /// </summary>
    static void Main()
    {
        // Define temporary file paths for the generated image and the output text file.
        string imagePath = Path.Combine(Path.GetTempPath(), "mailmark.tif");
        string outputPath = Path.Combine(Path.GetTempPath(), "mailmark_itemid.txt");

        // Create Mailmark 4‑state (Type L) codetext with sample data.
        MailmarkCodetext mailmark = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        // Generate the barcode image and save it as a TIFF file.
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Adjust the X‑dimension (module size) for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath, BarCodeImageFormat.Tiff);
        }

        // Variable to hold the extracted ItemID after decoding.
        int extractedItemId = 0;

        // Read the barcode from the TIFF image, decode it as Mailmark, and parse the codetext.
        using (var reader = new BarCodeReader(imagePath, DecodeType.Mailmark))
        {
            foreach (var result in reader.ReadBarCodes())
            {
                // Attempt to decode the complex Mailmark codetext.
                MailmarkCodetext decoded = ComplexCodetextReader.TryDecodeMailmark(result.CodeText);
                if (decoded != null)
                {
                    // Retrieve the ItemID from the decoded data.
                    extractedItemId = decoded.ItemID;
                    break; // Stop after the first successful decode.
                }
            }
        }

        // Write the extracted ItemID to a plain‑text file.
        using (var writer = new StreamWriter(outputPath, false))
        {
            writer.WriteLine(extractedItemId);
        }

        // Indicate successful completion.
        Console.WriteLine($"ItemID {extractedItemId} saved to {outputPath}");
    }
}