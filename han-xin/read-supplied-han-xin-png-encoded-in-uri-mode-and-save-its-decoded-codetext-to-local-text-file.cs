// Title: Decode Han Xin QR Code from PNG and Save Text to File
// Description: Demonstrates how to read a Han Xin barcode encoded in URI mode from a PNG image using Aspose.BarCode and write the decoded text to a local file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of BarCodeReader, BarCodeResult, and DecodeType to extract data from images. Typical scenarios include processing scanned documents, automating data entry, and integrating barcode decoding into backend services. Developers often need to read various symbologies, handle missing files, and persist decoded information for further processing.
// Prompt: Read a supplied Han Xin PNG encoded in URI mode and save its decoded CodeText to a local text file.
// Tags: hanxin, barcode, decoding, file-output, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a Han Xin barcode from a PNG image and saves the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path.
        string imagePath = "hanxin_uri.png";
        string outputPath = "decoded.txt";

        // Verify that the input image exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Input file not found: {imagePath}");
            return;
        }

        // Variable to hold the decoded barcode text.
        string decodedText = string.Empty;

        // Create a BarCodeReader for the specified image and Han Xin symbology.
        using (var reader = new BarCodeReader(imagePath, DecodeType.HanXin))
        {
            // Iterate through detected barcodes (expecting only one) and capture its CodeText.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                decodedText = result.CodeText ?? string.Empty;
                break; // Stop after the first result.
            }
        }

        // Attempt to write the decoded text to the output file, handling any I/O errors.
        try
        {
            File.WriteAllText(outputPath, decodedText);
            Console.WriteLine($"Decoded text saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}