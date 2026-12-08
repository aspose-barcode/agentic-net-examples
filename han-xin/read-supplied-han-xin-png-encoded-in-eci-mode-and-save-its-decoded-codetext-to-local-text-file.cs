// Title: Read Han Xin barcode from PNG and save decoded text
// Description: This example reads a Han Xin barcode encoded in ECI mode from a PNG image file and writes the decoded CodeText to a local text file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition using BarCodeReader and DecodeType.HanXin. Typical scenarios include extracting data from scanned images, processing ECI‑encoded barcodes, and persisting results. Developers working with barcode scanning, image processing, or data extraction often use these APIs to integrate barcode reading into .NET applications.
// Prompt: Read a supplied Han Xin PNG encoded in ECI mode and save its decoded CodeText to a local text file.
// Tags: hanxin, barcode, decoding, eci, text file, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a Han Xin barcode from an image and saving the decoded text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Reads the barcode and writes the result to a file.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string inputImagePath = "hanxin.png";
        string outputTextPath = "decoded.txt";

        // Verify that the input image exists before attempting to read
        if (!File.Exists(inputImagePath))
        {
            Console.WriteLine($"Input file not found: {inputImagePath}");
            return;
        }

        // Initialize the barcode reader for Han Xin symbology
        using (var reader = new BarCodeReader(inputImagePath, DecodeType.HanXin))
        {
            // Attempt to read barcodes from the image
            var results = reader.ReadBarCodes();

            // Check if any barcode was detected
            if (results != null && results.Length > 0)
            {
                // Retrieve the decoded text; fallback to empty string if null
                string codeText = results[0].CodeText ?? string.Empty;
                try
                {
                    // Write the decoded text to the specified output file
                    File.WriteAllText(outputTextPath, codeText);
                    Console.WriteLine($"Decoded text saved to: {outputTextPath}");
                }
                catch (Exception ex)
                {
                    // Handle any I/O errors that may occur during file write
                    Console.WriteLine($"Failed to write output file: {ex.Message}");
                }
            }
            else
            {
                // No barcode was found in the provided image
                Console.WriteLine("No barcode detected in the image.");
            }
        }
    }
}