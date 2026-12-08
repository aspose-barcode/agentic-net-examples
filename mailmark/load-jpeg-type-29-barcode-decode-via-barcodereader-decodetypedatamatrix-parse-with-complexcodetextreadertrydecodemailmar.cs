// Title: Decode Mailmark 2D Type_29 barcode and extract CustomerContent
// Description: Loads a JPEG image containing a Mailmark Type_29 DataMatrix barcode, decodes it, parses the Mailmark 2D codetext, and writes the extracted CustomerContent to a text file.
// Category-Description: This example demonstrates Aspose.BarCode barcode reading and complex barcode parsing. It uses BarCodeReader with DecodeType.DataMatrix to detect DataMatrix symbols, then leverages ComplexCodetextReader to interpret Mailmark 2D codetext. Typical scenarios include extracting embedded information from postal Mailmark barcodes for mail processing or data integration workflows. Developers often need to read barcode images, parse specialized codetext structures, and persist extracted fields.
// Prompt: Load JPEG Type_29 barcode, decode via BarCodeReader DecodeType.DataMatrix, parse with ComplexCodetextReader.TryDecodeMailmark2D, extract CustomerContent, and write to text file.
// Tags: barcode, datamatrix, mailmark, decoding, reading, complexcodetext, aspose.barcode, file-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates how to read a Mailmark 2D Type_29 barcode from an image,
/// decode its complex codetext, extract the CustomerContent field, and save it to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs image loading, barcode detection, codetext parsing,
    /// and writes the extracted CustomerContent to a text file.
    /// </summary>
    static void Main()
    {
        // Build full paths for the input image and the output text file.
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "Mailmark2DType29.jpg");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CustomerContent.txt");

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for DataMatrix decoding on the specified image.
        using (var reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            // Read all barcodes found in the image.
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Open a StreamWriter to create/overwrite the output text file.
            using (var writer = new StreamWriter(outputPath, false))
            {
                // Process each detected barcode result.
                foreach (BarCodeResult result in results)
                {
                    // Attempt to parse the Mailmark 2D codetext from the barcode's raw text.
                    Mailmark2DCodetext mailmark = ComplexCodetextReader.TryDecodeMailmark2D(result.CodeText);
                    if (mailmark != null)
                    {
                        // Write the extracted CustomerContent to the file and display it.
                        writer.WriteLine(mailmark.CustomerContent);
                        Console.WriteLine($"CustomerContent: {mailmark.CustomerContent}");
                    }
                }
            }
        }

        // Notify the user that the extraction has been saved.
        Console.WriteLine($"Customer content written to {outputPath}");
    }
}