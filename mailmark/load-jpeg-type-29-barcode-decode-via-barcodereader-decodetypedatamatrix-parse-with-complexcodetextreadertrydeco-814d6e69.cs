// Title: Decode Mailmark2D barcode from JPEG and extract ItemID
// Description: Demonstrates loading a JPEG image containing a Type_29 Mailmark2D barcode, decoding it with BarCodeReader, parsing the complex codetext, and saving the extracted ItemID to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on DataMatrix decoding and complex barcode parsing. It showcases the use of BarCodeReader with DecodeType.DataMatrix and ComplexCodetextReader for Mailmark2D, a common requirement for postal and logistics applications where developers need to extract structured information such as ItemID from scanned images.
// Prompt: Load JPEG Type_29 barcode, decode via BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract ItemID, and save to text file.
// Tags: datamatrix, mailmark2d, barcode decoding, complexcodetextreader, itemid extraction, file output, aspnet.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates decoding a Mailmark2D barcode from a JPEG image and extracting the ItemID.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the image, reads the barcode, parses the Mailmark2D codetext, and writes the ItemID to a file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Path to the source JPEG image containing the Type_29 Mailmark2D barcode.
        string imagePath = "mailmark2d_type29.jpg";

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for DataMatrix decoding.
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            // Attempt to read all barcodes present in the image.
            var results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Process each detected barcode.
            foreach (var result in results)
            {
                // Try to decode the complex Mailmark2D codetext.
                var mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark == null)
                {
                    Console.WriteLine("Failed to decode Mailmark2D codetext.");
                    continue;
                }

                // Extract the ItemID from the decoded Mailmark2D object.
                string itemId = mailmark.ItemID.ToString();

                // Define the output text file path.
                string outputPath = "ItemID.txt";

                // Write the ItemID to the text file.
                File.WriteAllText(outputPath, itemId);
                Console.WriteLine($"ItemID {itemId} saved to {outputPath}");
            }
        }
    }
}