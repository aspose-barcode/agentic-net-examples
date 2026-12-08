// Title: Extract QR Code raw bytes and save to binary file
// Description: Demonstrates loading a QR code image, decoding it with Aspose.BarCode, retrieving the raw CodeBytes, and writing them to a .bin file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with DecodeType.QR to obtain low‑level byte data from a QR code. Typical use cases include extracting embedded binary payloads, custom data processing, or saving the raw code for later analysis. Developers working with barcode decoding often need to access CodeBytes for non‑textual content, and this snippet shows the essential API calls.
// Prompt: Load the QR PNG from a supplied local file, retrieve result.CodeBytes, write bytes to qr55.bin.
// Tags: qr, barcode, decode, codebytes, binary output, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program that reads a QR code image, extracts its raw byte data, and saves it to a binary file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional image path argument, decodes the first QR code found,
    /// and writes its CodeBytes to "qr55.bin".
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input image path.</param>
    static void Main(string[] args)
    {
        // Determine input file path: use first argument if provided, otherwise default to "sample_qr.png"
        string inputPath = args.Length > 0 ? args[0] : "sample_qr.png";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Define output binary file name
        string outputPath = "qr55.bin";
        bool written = false;

        // Initialize BarCodeReader for QR decoding
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.QR))
        {
            // Iterate through detected barcodes (process only the first one)
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Retrieve raw byte data from the barcode result
                byte[] codeBytes = result.CodeBytes;

                if (codeBytes != null && codeBytes.Length > 0)
                {
                    // Write the raw bytes to the output file
                    File.WriteAllBytes(outputPath, codeBytes);
                    Console.WriteLine($"CodeBytes written to {outputPath} (length: {codeBytes.Length})");
                    written = true;
                }
                else
                {
                    Console.WriteLine("No CodeBytes found in the barcode result.");
                }

                break; // Process only the first barcode
            }
        }

        // Inform the user if no barcode was successfully read
        if (!written)
        {
            Console.WriteLine("No barcode was read from the image.");
        }
    }
}