// Title: Decode a DataMatrix PNG and save the Unicode text to a file
// Description: This example shows how to use Aspose.BarCode's BarCodeReader to read a DataMatrix barcode from a PNG image, enable automatic encoding detection, and write the decoded Unicode string to a text file.
// Category-Description: Aspose.BarCode barcode reading examples demonstrate how to recognize various symbologies such as DataMatrix, QR, and Code128. The key API classes include BarCodeReader, BarCodeResult, and DecodeType. Typical use cases involve extracting embedded data from images for inventory, tracking, or document processing, where developers often need to handle different encodings and output formats.
// Prompt: Read the DataMatrix PNG from a supplied local file with BarCodeReader, enable DetectEncoding, write decoded Unicode text to dm14.txt.
// Tags: datamatrix, barcode, read, decode, textfile, aspose.barcode, encoding, detection

using System;
using System.IO;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a DataMatrix barcode from a PNG file,
/// enabling automatic encoding detection, and writing the decoded
/// Unicode text to a plain‑text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Accepts an optional file path argument,
    /// decodes the first DataMatrix barcode found, and saves the result.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument may be the input PNG path.</param>
    static void Main(string[] args)
    {
        // Determine the input PNG file path: use the first argument if supplied, otherwise default to "datamatrix.png".
        string inputPath = args.Length > 0 ? args[0] : "datamatrix.png";

        // Verify that the specified file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Define the output text file name and a variable to hold the decoded text.
        string outputPath = "dm14.txt";
        string decodedText = null;

        // Create a BarCodeReader configured for DataMatrix decoding.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
        {
            // Enable automatic detection of the barcode's character encoding.
            reader.BarcodeSettings.DetectEncoding = true;

            // Iterate through detected barcodes; take the first result.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                decodedText = result.CodeText;
                break; // Only the first barcode is needed.
            }
        }

        // If a barcode was successfully decoded, write the text to the output file.
        if (decodedText != null)
        {
            File.WriteAllText(outputPath, decodedText);
            Console.WriteLine($"Decoded text written to {outputPath}");
        }
        else
        {
            Console.WriteLine("No DataMatrix barcode detected in the image.");
        }
    }
}