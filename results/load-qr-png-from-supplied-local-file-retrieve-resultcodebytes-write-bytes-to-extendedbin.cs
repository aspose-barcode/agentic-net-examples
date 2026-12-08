// Title: Extract QR Code raw bytes and save to binary file
// Description: Demonstrates loading a QR code image, decoding it with Aspose.BarCode, retrieving the raw CodeBytes, and writing them to a binary file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with DecodeType.QR to obtain low‑level byte data from a scanned QR code. Developers often need to access the raw payload for custom processing, storage, or further binary analysis, and this snippet shows the typical workflow with BarCodeReader, BarCodeResult.CodeBytes, and System.IO file operations.
// Prompt: Load the QR PNG from a supplied local file, retrieve result.CodeBytes, write bytes to extended.bin.
// Tags: qr, barcode, recognition, codebytes, binary output, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that reads a QR code image, extracts its raw byte payload, and saves it to a binary file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional file path argument; defaults to "qr.png". Decodes the QR code,
    /// writes the CodeBytes to "extended.bin", and reports status to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input image path.</param>
    static void Main(string[] args)
    {
        // Determine input file path: use first argument if provided, otherwise default to "qr.png".
        string inputPath = args.Length > 0 ? args[0] : "qr.png";

        // Verify that the specified file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Initialize BarCodeReader for QR decoding using the input image.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.QR))
        {
            // Iterate through all detected barcode results in the image.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Check that the result contains raw byte data.
                if (result.CodeBytes != null && result.CodeBytes.Length > 0)
                {
                    // Define output file name and write the raw bytes to it.
                    string outputPath = "extended.bin";
                    File.WriteAllBytes(outputPath, result.CodeBytes);
                    Console.WriteLine($"CodeBytes written to {outputPath}");
                }
                else
                {
                    // Inform the user when no raw byte data is available in the result.
                    Console.WriteLine("No CodeBytes found in the barcode result.");
                }
            }
        }
    }
}