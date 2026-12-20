// Title: Decode Mailmark2D Type_29 barcode and extract CustomerContent
// Description: Demonstrates loading a PNG image containing a Type‑29 Mailmark2D barcode, decoding it as DataMatrix, parsing the complex codetext to retrieve the CustomerContent field, and saving the result to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition and complex barcode parsing category. It shows how to use BarCodeReader with DecodeType.DataMatrix together with ComplexCodetextReader to interpret Mailmark2D (Type‑29) barcodes, extract embedded data such as CustomerContent, and write it to an external file. Developers working with postal or logistics barcodes often need to decode DataMatrix symbols and parse their structured fields using these APIs.
// Prompt: Load PNG Type_29 barcode with CustomerContent, decode via BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: barcode, datamatrix, mailmark2d, customercontent, decode, read, write, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that decodes a Mailmark2D Type‑29 barcode and extracts the CustomerContent field.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that performs the decoding, parsing, and file output.
    /// </summary>
    static void Main()
    {
        // Define input image and output text file paths.
        string imagePath = "Mailmark2D_Type29.png";
        string outputPath = "CustomerContent.txt";

        // Verify that the image file exists before proceeding.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Set the decode type to DataMatrix, which matches the barcode format.
        BaseDecodeType decodeType = DecodeType.DataMatrix;

        // Initialize the barcode reader for the specified image and decode type.
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            // Read all barcodes detected in the image.
            var results = reader.ReadBarCodes();

            // If no barcodes were found, inform the user and exit.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Open a StreamWriter to write extracted CustomerContent to the output file.
            using (var writer = new StreamWriter(outputPath, false))
            {
                // Iterate through each detected barcode result.
                foreach (var result in results)
                {
                    // Skip results with empty or null CodeText.
                    if (string.IsNullOrEmpty(result.CodeText))
                        continue;

                    // Attempt to parse the complex Mailmark2D codetext.
                    Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                    if (mailmark == null)
                        continue; // Not a Mailmark2D barcode; skip.

                    // Write the extracted CustomerContent to the output file.
                    writer.WriteLine(mailmark.CustomerContent);
                }
            }
        }

        // Inform the user that the operation completed successfully.
        Console.WriteLine($"Customer content written to {outputPath}");
    }
}