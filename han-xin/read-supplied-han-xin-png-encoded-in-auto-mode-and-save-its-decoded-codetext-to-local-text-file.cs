// Title: Decode Han Xin barcode from PNG and save text to file
// Description: Demonstrates reading a Han Xin barcode encoded in Auto mode from a PNG image using Aspose.BarCode and writing the decoded text to a local file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It showcases the use of BarCodeReader with DecodeType.HanXin to extract CodeText from an image. Typical scenarios include processing scanned documents, inventory labels, or QR‑like symbols where Han Xin symbology is used. Developers often need to read barcodes from files, handle missing or unreadable data, and persist the results for downstream processing.
// Prompt: Read a supplied Han Xin PNG encoded in Auto mode and save its decoded CodeText to a local text file.
// Tags: hanxin, barcode, decoding, file-output, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a Han Xin barcode from an image file and writes the decoded text to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path.
        string inputImagePath = "hanxin.png";
        string outputTextPath = "decoded.txt";

        // Verify that the input image exists before attempting to read it.
        if (!File.Exists(inputImagePath))
        {
            Console.WriteLine($"Input file not found: {inputImagePath}");
            return;
        }

        string decodedText = string.Empty;

        // Initialize the barcode reader for Han Xin symbology.
        using (var reader = new BarCodeReader(inputImagePath, DecodeType.HanXin))
        {
            // Attempt to read all barcodes present in the image.
            var results = reader.ReadBarCodes();

            // Check if any barcodes were detected.
            if (results != null && results.Length > 0)
            {
                // Concatenate each decoded CodeText, separating lines with the environment newline.
                foreach (var result in results)
                {
                    decodedText += result.CodeText + Environment.NewLine;
                }

                // Remove the trailing newline character(s) added in the loop.
                decodedText = decodedText.TrimEnd(Environment.NewLine.ToCharArray());
            }
            else
            {
                Console.WriteLine("No barcode detected in the image.");
                return;
            }
        }

        // Write the decoded text to the specified output file, handling any I/O errors.
        try
        {
            File.WriteAllText(outputTextPath, decodedText);
            Console.WriteLine($"Decoded text saved to: {outputTextPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}