// Title: Decode 2D Barcodes from PNG using single‑threaded BarCodeReader
// Description: The example reads a PNG image, decodes all 2‑dimensional barcodes using Aspose.BarCode's BarCodeReader with specific processor settings, and writes the extracted text to a file.
// Category-Description: This sample belongs to the Aspose.BarCode barcode recognition category, illustrating how to configure the BarCodeReader processor for controlled threading and decode 2D symbologies. It showcases key API classes such as BarCodeReader, DecodeType, and BarCodeResult, which developers commonly use for batch processing, performance tuning, and extracting data from images in automation pipelines.
// Prompt: Read a supplied PNG using DecodeType.Types2D and BarCodeReader.ProcessorSettings (UseAllCores=false, UseOnlyThisCoresCount=1, MaxAdditionalAllowedThreads=0); save decoded text to a local file.
// Tags: 2d, barcode, decode, png, file-output, aspose.barcode, barcodereader, processor-settings

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a PNG image, decoding all 2D barcodes with single‑threaded settings,
/// and saving the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string inputPath = "sample.png";
        string outputPath = "decoded.txt";

        // Verify that the input PNG exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure the BarCodeReader to use a single core (no additional threads)
        BarCodeReader.ProcessorSettings.UseAllCores = false;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 1;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 0;

        // Initialize the reader for all 2D barcode types
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Types2D))
        {
            // Perform the decoding operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were found, write an empty file and exit
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcodes detected.");
                File.WriteAllText(outputPath, string.Empty);
                return;
            }

            // Write each decoded text line to the output file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }

            Console.WriteLine($"Decoded {results.Length} barcode(s). Output written to {outputPath}");
        }
    }
}