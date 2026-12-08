// Title: Decode QR, DataMatrix, PDF417, and Mailmark barcodes from PNG and save ASCII text
// Description: This example reads a PNG image, extracts supported barcode types, decodes their payloads using ASCII encoding, and writes each decoded string to a text file.
// Category-Description: Demonstrates barcode recognition using Aspose.BarCode's BarCodeReader for common 2‑D symbologies (QR, DataMatrix, PDF417, Mailmark). It shows how to load an image, specify multiple DecodeType values, retrieve the code text with a specific encoding, and persist results. Useful for developers needing batch decoding of scanned documents or images in .NET applications.
// Prompt: Read a PNG image, decode payloads using GetCodeText(Encoding.ASCII), and save the ASCII strings to a text file.
// Tags: barcode, qr, datamatrix, pdf417, mailmark, decoding, ascii, textfile, aspose.barcode, csharp

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a PNG image, decoding various 2‑D barcodes, and writing the ASCII results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional input and output file paths, performs barcode decoding, and writes results.
    /// </summary>
    /// <param name="args">Command‑line arguments: [0] input PNG path, [1] output text file path.</param>
    static void Main(string[] args)
    {
        // Determine input and output file paths, using defaults if not provided.
        string inputPath = args.Length > 0 ? args[0] : "sample.png";
        string outputPath = args.Length > 1 ? args[1] : "decoded.txt";

        // Verify that the input image exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Initialize BarCodeReader for the specified image and the desired barcode symbologies.
            using (BarCodeReader reader = new BarCodeReader(
                inputPath,
                DecodeType.QR,
                DecodeType.DataMatrix,
                DecodeType.Pdf417,
                DecodeType.Mailmark))
            {
                // Open a StreamWriter to create the output text file using ASCII encoding.
                using (StreamWriter writer = new StreamWriter(outputPath, false, Encoding.ASCII))
                {
                    // Iterate through all detected barcodes in the image.
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        // Decode the barcode payload as an ASCII string.
                        string decoded = result.GetCodeText(Encoding.ASCII);
                        // Write each decoded string on a new line in the output file.
                        writer.WriteLine(decoded);
                    }
                }
            }

            Console.WriteLine($"Decoding completed. Results saved to: {outputPath}");
        }
        catch (ArgumentException ex)
        {
            // Handle errors related to loading the image (e.g., unsupported format).
            Console.WriteLine($"Error loading image: {ex.Message}");
        }
        catch (Exception ex)
        {
            // Catch any unexpected exceptions and report them.
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}