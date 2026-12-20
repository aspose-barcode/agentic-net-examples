// Title: Decode Mailmark Barcode from TIFF and Export Format Values
// Description: This example loads a TIFF image containing a Mailmark (Type C) barcode, decodes it using Aspose.BarCode, extracts the Mailmark format information, and writes the results to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode reading and complex barcode parsing techniques. It utilizes BarCodeReader with DecodeType.Mailmark to detect Mailmark symbols, then employs ComplexCodetextReader to interpret the decoded text. Ideal for developers needing to process Mailmark barcodes in documents, extract structured data, and persist it for downstream processing.
// Prompt: Load TIFF Type C barcode, decode with BarCodeReader DecodeType.Mailmark, parse via ComplexCodetextReader.TryDecodeMailmark, extract Format property, and write to text file.
// Tags: mailmark, tiff, barcode decoding, complex barcode, format extraction, aspose.barcode, file output

using System;
using System.IO;
using System.Text;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Sample program that reads Mailmark barcodes from a TIFF image,
/// extracts their format values, and writes them to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Path to the input TIFF image containing Mailmark (Type C) barcodes.
        string imagePath = "Mailmark4State.tif";

        // Path to the output text file where extracted format values will be saved.
        string outputPath = "MailmarkFormat.txt";

        // Verify that the input image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Specify that we want to decode Mailmark barcodes.
        BaseDecodeType decodeType = DecodeType.Mailmark;

        // Initialize the barcode reader with the image path and the desired decode type.
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            // Perform the barcode detection and decoding.
            var results = reader.ReadBarCodes();

            // If no barcodes were found, inform the user and exit.
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No Mailmark barcode detected.");
                return;
            }

            // Accumulate the extracted format values.
            var sb = new StringBuilder();

            // Iterate through each detected barcode result.
            foreach (var result in results)
            {
                // Attempt to parse the Mailmark data from the raw code text.
                var mailmark = ComplexCodetextReader.TryDecodeMailmark(result.CodeText);
                if (mailmark == null)
                {
                    // Skip entries that could not be parsed as Mailmark.
                    continue;
                }

                // Append the string representation of the Format enum to the output.
                sb.AppendLine(mailmark.Format.ToString());
            }

            // Write all collected format values to the specified text file.
            File.WriteAllText(outputPath, sb.ToString());
            Console.WriteLine($"Format values written to {outputPath}");
        }
    }
}