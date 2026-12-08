// Title: Decode Han Xin barcode from PNG and save text to file
// Description: Demonstrates how to read a Han Xin QR code stored in a PNG image using Aspose.BarCode and write the decoded text to a local file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with DecodeType.HanXin to extract encoded data. Typical use cases include processing scanned images of Han Xin codes in logistics or inventory systems, where developers need to programmatically retrieve the embedded Unicode text. The example showcases key classes such as BarCodeReader, DecodeType, and standard .NET file I/O for saving results.
// Prompt: Read a supplied Han Xin PNG encoded in Unicode mode and save its decoded CodeText to a local text file.
// Tags: hanxin, barcode, decode, text file, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a Han Xin barcode from an image file and writes the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path.
        string inputPath = "hanxin.png";
        string outputPath = "decoded.txt";

        // Verify that the input file exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Create a BarCodeReader configured for Han Xin decoding.
        using (var reader = new BarCodeReader(inputPath, DecodeType.HanXin))
        {
            // Attempt to read barcodes from the image.
            var results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Extract the decoded text from the first detected barcode.
            string codeText = results[0].CodeText;

            // Write the decoded text to the specified output file.
            File.WriteAllText(outputPath, codeText);
            Console.WriteLine($"Decoded text saved to {outputPath}");
        }
    }
}