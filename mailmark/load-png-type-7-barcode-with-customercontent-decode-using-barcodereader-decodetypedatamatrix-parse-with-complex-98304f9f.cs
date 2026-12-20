// Title: Extract CustomerContent from Mailmark2D Type_7 Barcode
// Description: Demonstrates loading a PNG image containing a Mailmark2D Type_7 barcode, decoding it with BarCodeReader, parsing the complex codetext, and saving the embedded CustomerContent to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode decoding and complex codetext processing category. It showcases the use of BarCodeReader with DecodeType.DataMatrix and ComplexCodetextReader to interpret Mailmark2D barcodes, a common requirement for postal and logistics applications where custom data (CustomerContent) must be extracted and persisted. Developers working with advanced barcode symbologies can refer to this pattern for reading, parsing, and handling complex barcode payloads.
// Prompt: Load PNG Type_7 barcode with CustomerContent, decode using BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: barcode, datamatrix, mailmark, complexcodetext, extract, file-output, aspose.barcode, aspose.complexbarcode

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates extracting CustomerContent from a Mailmark2D Type_7 barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads the barcode, parses the codetext, and writes CustomerContent to a file.
    /// </summary>
    static void Main()
    {
        // Define the input image path and the output text file path.
        string imagePath = "mailmark2d_type7.png";
        string outputPath = "CustomerContent.txt";

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the BarCodeReader for DataMatrix decoding.
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            // Iterate through all detected barcodes in the image.
            foreach (var result in reader.ReadBarCodes())
            {
                // Attempt to parse the codetext as a Mailmark2D structure.
                Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark != null && !string.IsNullOrEmpty(mailmark.CustomerContent))
                {
                    // Write the extracted CustomerContent to the specified text file.
                    File.WriteAllText(outputPath, mailmark.CustomerContent);
                    Console.WriteLine($"CustomerContent extracted and saved to {outputPath}");
                }
            }
        }
    }
}