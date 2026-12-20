// Title: Decode Mailmark2D barcode from TIFF Type_7 and extract ItemID
// Description: Demonstrates loading a TIFF image containing a Mailmark2D (DataMatrix) barcode, decoding it with Aspose.BarCode, parsing the complex codetext, and saving the extracted ItemID to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on DataMatrix decoding and complex barcode parsing. It showcases the use of BarCodeReader with DecodeType.DataMatrix and ComplexCodetextReader to handle Mailmark2D codes, a common requirement for postal and logistics applications where developers need to extract structured information such as ItemID from scanned images.
// Prompt: Load TIFF Type_7 barcode, decode using BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract ItemID, and save to text file.
// Tags: datamatrix, mailmark2d, barcode decoding, complexcodetext, itemid extraction, aspose.barcode, tiff

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates decoding a Mailmark2D barcode from a TIFF image and extracting the ItemID.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the image, reads the barcode, parses the Mailmark2D codetext, and writes the ItemID to a file.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string inputPath = "mailmark2d_type7.tif";
        string outputPath = "ItemID.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Initialize BarCodeReader to decode DataMatrix barcodes from the TIFF image
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
            {
                // Iterate through all detected barcodes in the image
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Attempt to parse the result as a Mailmark2D complex codetext
                    Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                    if (mailmark != null)
                    {
                        // Extract the ItemID from the parsed Mailmark2D object
                        string itemId = mailmark.ItemID.ToString();

                        // Write the ItemID to the specified output file
                        File.WriteAllText(outputPath, itemId);
                        Console.WriteLine($"ItemID extracted and saved: {itemId}");
                        return; // Exit after successful extraction
                    }
                }

                // No Mailmark2D barcode was found in the image
                Console.WriteLine("No Mailmark2D barcode detected in the image.");
            }
        }
        catch (Exception ex)
        {
            // Handle any unexpected errors during processing
            Console.WriteLine($"Error during processing: {ex.Message}");
        }
    }
}