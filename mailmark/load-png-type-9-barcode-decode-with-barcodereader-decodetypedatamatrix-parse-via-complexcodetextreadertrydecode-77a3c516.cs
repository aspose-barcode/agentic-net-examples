// Title: Decode Mailmark2D Type_9 barcode and extract ItemID to a text file
// Description: Loads a PNG image containing a Mailmark2D Type 9 barcode, decodes it using BarCodeReader with DataMatrix, parses the codetext to retrieve the ItemID, and writes the IDs to a text file.
// Category-Description: This example belongs to the barcode reading and complex codetext parsing category of Aspose.BarCode. It demonstrates using BarCodeReader to detect DataMatrix barcodes and ComplexCodetextReader to interpret Mailmark2D codetext. Developers often need to extract specific fields such as ItemID from Mailmark2D barcodes for logistics, tracking, and inventory management scenarios.
// Prompt: Load PNG Type_9 barcode, decode with BarCodeReader DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, extract ItemID, and save to text file.
// Tags: mailmark2d, datamatrix, barcode reading, complexcodetext, itemid extraction, text file output, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates decoding a Mailmark2D Type_9 barcode from an image,
/// extracting the ItemID, and saving it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Loads the image, reads the barcode,
    /// parses the Mailmark2D codetext, and writes ItemID values to a file.
    /// </summary>
    static void Main()
    {
        // Path to the PNG image containing the Mailmark2D Type_9 barcode.
        string imagePath = "Mailmark2D_Type9.png";

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Destination file for the extracted ItemID(s).
        string outputPath = "ItemID.txt";

        // Initialize the barcode reader for DataMatrix symbology.
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            bool anyFound = false; // Tracks whether any valid Mailmark2D barcode was decoded.

            // Open a StreamWriter to create/overwrite the output text file.
            using (var writer = new StreamWriter(outputPath, false))
            {
                // Iterate through all detected barcodes in the image.
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Attempt to parse the codetext as a Mailmark2D structure.
                    Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                    if (mailmark == null)
                        continue; // Skip if the codetext is not a valid Mailmark2D.

                    anyFound = true; // At least one valid barcode was processed.

                    // Write the extracted ItemID to the output file.
                    writer.WriteLine(mailmark.ItemID);
                }
            }

            // If no Mailmark2D barcodes were found, inform the user and create an empty file.
            if (!anyFound)
            {
                Console.WriteLine("No Mailmark2D barcode decoded.");
                File.WriteAllText(outputPath, string.Empty);
            }
            else
            {
                Console.WriteLine($"ItemID(s) saved to {outputPath}");
            }
        }
    }
}