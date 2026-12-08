// Title: Decode Mailmark 2D Type_7 barcode and extract CustomerContent
// Description: This example loads a PNG image containing a Mailmark 2D Type_7 barcode, decodes it using Aspose.BarCode's BarCodeReader with DecodeType.DataMatrix, parses the complex codetext to retrieve the CustomerContent field, and writes the extracted text to a file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition and complex codetext parsing for Mailmark 2D symbology. It showcases the use of BarCodeReader, DecodeType, ComplexCodetextReader, and Mailmark2DCodetext to extract embedded data, a common requirement in logistics and mailing applications where developers need to read and process Mailmark barcodes.
// Prompt: Load PNG Type_7 barcode, decode with BarCodeReader DecodeType.DataMatrix, parse via ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: barcode, datamatrix, mailmark, complexcodetext, extraction, file-output, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that reads a Mailmark 2D Type_7 barcode from a PNG file,
/// extracts the CustomerContent field, and saves it to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input PNG file (Mailmark 2D Type_7) and output text file paths
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "Mailmark2DType7.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CustomerContent.txt");

        // Verify that the input image exists before attempting to read it
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize BarCodeReader to decode DataMatrix barcodes from the image
        using (var reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
        {
            // Iterate through all detected barcodes (normally only one for this example)
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Attempt to parse the complex Mailmark 2D codetext
                Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                if (mailmark == null)
                {
                    // Not a Mailmark 2D barcode; continue to next result
                    continue;
                }

                // Retrieve the CustomerContent field (empty string if null)
                string content = mailmark.CustomerContent ?? string.Empty;

                // Write the extracted content to the output text file
                try
                {
                    File.WriteAllText(outputPath, content);
                    Console.WriteLine($"CustomerContent written to: {outputPath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to write output file: {ex.Message}");
                }

                // Process only the first recognized barcode and exit the loop
                break;
            }
        }
    }
}