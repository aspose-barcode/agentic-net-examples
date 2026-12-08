// Title: Read DataMatrix C40 barcode from PNG and save decoded text
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to decode a DataMatrix barcode encoded with C40 scheme from a local PNG file and write the result to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to configure BarCodeReader settings such as DetectEncoding, select a specific DecodeType (DataMatrix), and extract the decoded string. Typical use cases include processing scanned images, automating data extraction from printed labels, and integrating barcode decoding into .NET applications. Developers often need to read various symbologies, handle encoding detection, and persist results for downstream processing.
// Prompt: Read the DataMatrix C40 PNG from a supplied local file with BarCodeReader, enable DetectEncoding, save decoded text to c40_73.txt.
// Tags: datamatrix, c40, barcode reading, decoding, text output, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a DataMatrix barcode (C40 encoding) from a PNG file and saving the decoded text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional file path argument, decodes the barcode, and writes the result to c40_73.txt.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input image path.</param>
    static void Main(string[] args)
    {
        // Determine input file path: use first argument if provided, otherwise default to "c40.png".
        string inputPath = args.Length > 0 ? args[0] : "c40.png";

        // Verify that the input file exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Define the output text file path.
        string outputPath = "c40_73.txt";

        // Initialize BarCodeReader for DataMatrix symbology using the specified image.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
        {
            // Enable automatic detection of the text encoding used in the barcode.
            reader.BarcodeSettings.DetectEncoding = true;

            string decodedText = null;

            // Iterate through detected barcodes (expecting only one) and capture its text.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                decodedText = result.CodeText;
                break; // Stop after the first barcode is processed.
            }

            // If a barcode was successfully decoded, write the text to the output file.
            if (decodedText != null)
            {
                File.WriteAllText(outputPath, decodedText);
                Console.WriteLine($"Decoded text saved to {outputPath}");
            }
            else
            {
                Console.WriteLine("No barcode detected.");
            }
        }
    }
}