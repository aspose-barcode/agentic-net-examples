// Title: Extract CustomerContent from Mailmark2D Type_9 Barcode and Save to Text File
// Description: Loads a PNG image containing a Mailmark2D Type_9 barcode, decodes it, extracts the CustomerContent field, and writes it to a text file.
// Category-Description: This example demonstrates barcode reading and complex codetext parsing using Aspose.BarCode for .NET. It focuses on DataMatrix decoding, employing BarCodeReader and ComplexCodetextReader to interpret Mailmark2D barcodes, a common requirement for postal automation and mail sorting systems. Developers often need to extract embedded data such as CustomerContent from Mailmark2D symbols for downstream processing.
// Prompt: Load PNG Type_9 barcode with CustomerContent, decode using BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: datamatrix,mailmark2d,customercontent,barcode reading,complexcodetext,aspose.barcode,output file

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates how to read a Mailmark2D Type_9 barcode from an image,
/// extract the CustomerContent field, and write it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs image validation, barcode decoding,
    /// CustomerContent extraction, and file output.
    /// </summary>
    static void Main()
    {
        // Path to the input PNG image containing the Mailmark2D Type_9 barcode.
        string imagePath = "Mailmark2D_Type9.png";

        // Path for the output text file that will contain the extracted CustomerContent.
        string outputPath = "CustomerContent.txt";

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for DataMatrix decoding.
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            bool contentWritten = false;

            // Iterate through all detected barcodes in the image.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Attempt to parse the codetext as a Mailmark2D barcode.
                Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark == null)
                {
                    // Not a Mailmark2D barcode; continue to the next result.
                    continue;
                }

                // Retrieve the CustomerContent field; use empty string if null.
                string customerContent = mailmark.CustomerContent ?? string.Empty;

                try
                {
                    // Write the extracted CustomerContent to the output file.
                    File.WriteAllText(outputPath, customerContent);
                    Console.WriteLine($"CustomerContent extracted and written to {outputPath}");
                    contentWritten = true;
                }
                catch (Exception ex)
                {
                    // Report any I/O errors encountered while writing the file.
                    Console.WriteLine($"Failed to write output file: {ex.Message}");
                }

                // Since we only need the first valid Mailmark2D barcode, exit the loop.
                break;
            }

            // Inform the user if no suitable barcode with CustomerContent was found.
            if (!contentWritten)
            {
                Console.WriteLine("No Mailmark2D barcode with CustomerContent was decoded.");
            }
        }
    }
}