// Title: Decode Han Xin barcode from PNG and save decoded text to a file
// Description: This example reads a Han Xin barcode (Extended mode) embedded in a PNG image and writes the extracted CodeText to a local text file.
// Category-Description: Demonstrates barcode recognition using Aspose.BarCode's BarCodeReader with DecodeType.HanXin. It belongs to the barcode decoding category, illustrating how to load an image, detect a specific symbology, retrieve the CodeText, and persist the result. Developers commonly use these APIs for automated data capture, inventory systems, and document processing where Han Xin codes are encountered.
// Prompt: Read a supplied Han Xin PNG encoded in Extended mode and save its decoded CodeText to a local text file.
// Tags: hanxin, barcode, decoding, file-io, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that decodes a Han Xin barcode from an image file and saves the result to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional input and output file paths, decodes the barcode, and writes the CodeText.
    /// </summary>
    /// <param name="args">[0] optional input image path, [1] optional output text file path.</param>
    static void Main(string[] args)
    {
        // Determine input and output paths, using defaults if arguments are missing.
        string inputPath = args.Length > 0 ? args[0] : "hanxin.png";
        string outputPath = args.Length > 1 ? args[1] : "decoded.txt";

        // Verify that the input file exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Specify that we want to decode a Han Xin barcode.
        BaseDecodeType decodeType = DecodeType.HanXin;

        // Create a BarCodeReader for the image using the specified decode type.
        using (var reader = new BarCodeReader(inputPath, decodeType))
        {
            // Perform the recognition and retrieve all detected barcodes.
            var results = reader.ReadBarCodes();

            // If no barcodes were found, inform the user and exit.
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Extract the CodeText from the first detected barcode (or empty string if null).
            string codeText = results[0].CodeText ?? string.Empty;

            // Attempt to write the decoded text to the output file.
            try
            {
                File.WriteAllText(outputPath, codeText);
                Console.WriteLine($"Decoded text saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write output file: {ex.Message}");
            }
        }
    }
}