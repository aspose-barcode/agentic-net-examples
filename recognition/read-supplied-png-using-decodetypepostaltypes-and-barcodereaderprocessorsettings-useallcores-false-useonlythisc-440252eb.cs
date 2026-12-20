// Title: Decode Postal Barcodes from PNG and Save Result to Text File
// Description: Demonstrates how to read a PNG image containing postal barcodes using Aspose.BarCode's BarCodeReader with specific processor settings, then write the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader, DecodeType.PostalTypes, and ProcessorSettings for single‑threaded decoding. Developers often need to extract postal barcode data from scanned images and store the results for further processing; the code shows typical setup, reading, and file output.
// Prompt: Read a supplied PNG using DecodeType.PostalTypes and BarCodeReader.ProcessorSettings (UseAllCores=false, UseOnlyThisCoresCount=1, MaxAdditionalAllowedThreads=0); save decoded text to a local file.
// Tags: postal barcode, decode, png, file output, aspose.barcode, barcodereader, processorsettings, singlethreaded

using System;
using System.IO;
using System.Linq;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that decodes postal barcodes from a PNG image and writes the extracted text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Path to the input PNG file containing postal barcodes.
        string inputPath = "input.png";

        // Path where the decoded text will be saved.
        string outputPath = "decoded.txt";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure the barcode reader to use a single thread.
        BarCodeReader.ProcessorSettings.UseAllCores = false;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 1;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 0;

        // Specify that only postal barcode types should be decoded.
        BaseDecodeType decodeType = DecodeType.PostalTypes;

        // Create a BarCodeReader for the specified image and decode type.
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            // Perform the decoding operation and collect all results.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Concatenate the decoded texts, separating each with a new line.
            string outputText = string.Join(Environment.NewLine, results.Select(r => r.CodeText));

            // Attempt to write the concatenated text to the output file.
            try
            {
                File.WriteAllText(outputPath, outputText);
                Console.WriteLine($"Decoded text saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write output file: {ex.Message}");
            }
        }
    }
}