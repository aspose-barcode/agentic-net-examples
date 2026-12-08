// Title: Decode Han Xin Binary Barcode and Save CodeBytes to File
// Description: This example reads a Han Xin barcode encoded in binary mode from a PNG image and writes the decoded binary payload to a file.
// Category-Description: Demonstrates Aspose.BarCode barcode decoding operations, focusing on binary data extraction using BarCodeReader and BarCodeResult. Typical scenarios include processing Han Xin barcodes to retrieve embedded binary content for further processing or storage. Developers often use these APIs to integrate barcode scanning and data extraction into .NET applications.
// Prompt: Read a supplied Han Xin PNG encoded in Binary mode and save its decoded CodeBytes to a binary file.
// Tags: hanxin, barcode, decode, binary, codebytes, file-output, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program to decode a Han Xin binary barcode from an image and save the raw code bytes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional input and output file paths, decodes the barcode, and writes binary data.
    /// </summary>
    /// <param name="args">Command‑line arguments: [0] input image path, [1] output binary file path.</param>
    static void Main(string[] args)
    {
        // Determine input and output file paths, using defaults if not provided.
        string inputPath = args.Length > 0 ? args[0] : "hanxin_binary.png";
        string outputPath = args.Length > 1 ? args[1] : "decoded_bytes.bin";

        // Verify that the input image exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Specify that we are decoding a Han Xin barcode.
            BaseDecodeType decodeType = DecodeType.HanXin;

            // Create a reader for the image with the selected decode type.
            using (var reader = new BarCodeReader(inputPath, decodeType))
            {
                // Attempt to read all barcodes in the image.
                BarCodeResult[] results = reader.ReadBarCodes();

                // If no barcodes were found, inform the user and exit.
                if (results.Length == 0)
                {
                    Console.WriteLine("No barcode detected.");
                    return;
                }

                // Extract the binary payload (CodeBytes) from the first detected barcode.
                byte[] codeBytes = results[0].CodeBytes;

                // Ensure that the barcode actually contains binary data.
                if (codeBytes == null || codeBytes.Length == 0)
                {
                    Console.WriteLine("Decoded barcode does not contain binary data.");
                    return;
                }

                // Write the binary data to the specified output file.
                File.WriteAllBytes(outputPath, codeBytes);
                Console.WriteLine($"Decoded binary data saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any unexpected errors that occur during processing.
            Console.WriteLine($"Error during processing: {ex.Message}");
        }
    }
}