// Title: Decode 1D Barcodes from PNG and Save Text to File
// Description: Demonstrates reading a PNG image, decoding 1‑D barcodes using Aspose.BarCode, and writing the extracted text to a local file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to configure the BarCodeReader processor for single‑threaded operation, specify a decode type (Types1D), and process an image file. Developers commonly use these APIs to extract product codes, inventory identifiers, or any 1‑D symbology from scanned images in batch or automated workflows.
// Prompt: Read a supplied PNG using DecodeType.Types1D and BarCodeReader.ProcessorSettings (UseAllCores=false, UseOnlyThisCoresCount=1, MaxAdditionalAllowedThreads=0); save decoded text to a local file.
// Tags: 1d barcode, decode, png, aspose.barcode, barcodereader, processorsettings, fileoutput

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a PNG image, decoding 1‑D barcodes, and saving the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional image path argument, configures single‑threaded processing,
    /// decodes 1‑D barcodes, and writes each decoded value to "decoded.txt" in the same folder.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is the input PNG path.</param>
    static void Main(string[] args)
    {
        // Determine input PNG path (use first argument or default to "sample.png")
        string inputPath = args.Length > 0 ? args[0] : "sample.png";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure processor settings for single‑threaded execution
        BarCodeReader.ProcessorSettings.UseAllCores = false;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 1;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 0;

        // Specify that only 1‑D barcode types should be decoded
        BaseDecodeType decodeType = DecodeType.Types1D;

        // Build output file path in the same directory as the input image
        string outputPath = Path.Combine(Path.GetDirectoryName(inputPath) ?? "", "decoded.txt");

        // Create a BarCodeReader for the input image with the chosen decode type
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            // Perform the barcode reading operation
            var results = reader.ReadBarCodes();

            // Write each decoded barcode text to the output file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }
        }

        // Inform the user where the decoded text has been saved
        Console.WriteLine($"Decoded text saved to: {outputPath}");
    }
}