// Title: Decode Mailmark2D Type_29 barcode from PNG and extract ItemID
// Description: Demonstrates loading a PNG image containing a Type_29 Mailmark2D barcode, decoding it with BarCodeReader, parsing the complex codetext, and saving the extracted ItemID to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on DataMatrix decoding and complex barcode parsing. It showcases the use of BarCodeReader, DecodeType, and ComplexCodetextReader to handle Mailmark2D symbology, a common requirement for postal and logistics applications where developers need to extract structured data such as ItemID from scanned images.
// Prompt: Load PNG Type_29 barcode, decode via BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract ItemID, and save to text file.
// Tags: datamatrix, mailmark2d, barcode decoding, complexcodetextreader, itemid extraction, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates decoding a Mailmark2D Type_29 barcode from a PNG file and extracting the ItemID.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the image, decodes the barcode, parses the Mailmark2D data, and writes the ItemID to a text file.
    /// </summary>
    static void Main(string[] args)
    {
        // Path to the PNG image containing the Mailmark2D barcode
        string imagePath = "mailmark2d_type29.png";

        // Verify that the image file exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Set the decode type to DataMatrix, which is the symbology used by Mailmark2D Type_29
        BaseDecodeType decodeType = DecodeType.DataMatrix;

        // Initialize the BarCodeReader with the image path and the specified decode type
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            // Iterate through all barcodes detected in the image
            foreach (var result in reader.ReadBarCodes())
            {
                // Attempt to parse the barcode's codetext as a Mailmark2D structure
                var mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark == null)
                {
                    // If parsing fails, skip to the next barcode result
                    continue;
                }

                // Extract the ItemID from the parsed Mailmark2D object
                int itemId = mailmark.ItemID;

                // Define the output file path for saving the ItemID
                string outputPath = "ItemID.txt";

                // Write the ItemID value to the text file
                File.WriteAllText(outputPath, itemId.ToString());

                // Inform the user that the ItemID has been saved
                Console.WriteLine($"ItemID {itemId} saved to {outputPath}");
            }
        }
    }
}