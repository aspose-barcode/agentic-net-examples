// Title: Decode 1D Barcodes from PNG and Save Text to File
// Description: Demonstrates reading a PNG image, decoding 1‑dimensional barcodes using Aspose.BarCode, and writing the extracted text to a local file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It shows how to use BarCodeReader with specific DecodeType settings, configure ProcessorSettings for multithreaded execution, and handle the resulting BarCodeResult collection. Typical scenarios include batch processing of scanned documents, inventory automation, and extracting encoded data from images. Developers often need to read various symbologies efficiently and persist the decoded information for downstream processing.
// Prompt: Read a supplied PNG using DecodeType.Types1D and BarCodeReader.ProcessorSettings (UseAllCores=true); save decoded text to a local file.
// Tags: barcode, 1d, decode, png, file-output, aspose.barcode, barcodereader, multithreading

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a PNG image, decodes all 1‑dimensional barcodes,
/// and writes the extracted text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional image path argument, decodes barcodes,
    /// and saves the concatenated results to "decoded.txt".
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input PNG path.</param>
    static void Main(string[] args)
    {
        // Determine input image path (use first argument or default to "sample.png")
        string inputPath = args.Length > 0 ? args[0] : "sample.png";
        // Define output text file path
        string outputPath = "decoded.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Enable multithreaded barcode reading using all available CPU cores
        BarCodeReader.ProcessorSettings.UseAllCores = true;

        // Restrict decoding to 1‑dimensional symbologies
        BaseDecodeType decodeType = DecodeType.Types1D;

        // Create a BarCodeReader for the specified image and decode type
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            // Perform the decoding operation and collect all results
            BarCodeResult[] results = reader.ReadBarCodes();

            // Build a single string containing each decoded text on its own line
            var sb = new StringBuilder();
            foreach (BarCodeResult result in results)
            {
                sb.AppendLine(result.CodeText);
            }

            // Attempt to write the concatenated results to the output file
            try
            {
                File.WriteAllText(outputPath, sb.ToString());
                Console.WriteLine($"Decoded text saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write output file: {ex.Message}");
            }
        }
    }
}