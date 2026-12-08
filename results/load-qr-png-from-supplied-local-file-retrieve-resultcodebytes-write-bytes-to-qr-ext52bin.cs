// Title: Extract QR Code Raw Bytes and Save to Binary File
// Description: Loads a QR code image, decodes it, extracts the raw byte data, and writes the bytes to a .bin file.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, illustrating how to use BarCodeReader, DecodeType, and BarCodeResult to decode QR codes from images. Developers often need to retrieve the underlying byte payload of a barcode for further processing, storage, or transmission. The snippet shows typical steps: loading an image, detecting a barcode, accessing result.CodeBytes, and persisting the data.
// Prompt: Load the QR PNG from a supplied local file, retrieve result.CodeBytes, write bytes to qr_ext52.bin.
// Tags: qr, barcode, decode, codebytes, binary, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates how to read a QR code from an image file, retrieve its raw byte representation,
/// and save those bytes to a binary file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional image path, decodes the QR code, and writes the raw bytes to a .bin file.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the path to the QR code image.</param>
    static void Main(string[] args)
    {
        // Determine input file path: use first argument if provided, otherwise default to "qr.png".
        string inputPath = args.Length > 0 ? args[0] : "qr.png";

        // Verify that the specified file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the barcode reader for QR codes using the input image.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.QR))
        {
            // Iterate through all detected barcodes (expecting a single QR code).
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Retrieve the raw byte array representing the decoded QR code data.
                byte[] bytes = result.CodeBytes;

                // Build the output path in the same directory as the input image.
                string outputPath = Path.Combine(Path.GetDirectoryName(inputPath) ?? "", "qr_ext52.bin");

                // Write the byte array to a binary file, overwriting any existing file.
                using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    fs.Write(bytes, 0, bytes.Length);
                }

                Console.WriteLine($"Written {bytes.Length} bytes to {outputPath}");
                // Since we processed the first barcode, exit the loop.
                return;
            }
        }

        // If no barcode was detected, inform the user.
        Console.WriteLine("No barcode detected in the image.");
    }
}