// Title: Decode all supported barcodes from a PNG and save results to a text file
// Description: The example reads a PNG image, decodes any barcodes using Aspose.BarCode's all‑supported types, and writes the decoded text to a local file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, demonstrating how to configure the BarCodeReader processor settings for single‑threaded execution, use DecodeType.AllSupportedTypes to detect any barcode symbology, and write the extracted CodeText values to a file. Developers working with barcode scanning, image processing, or batch decoding can reference this pattern for quick integration of Aspose.BarCode's recognition API.
// Prompt: Read a supplied PNG using DecodeType.AllSupportedTypes and BarCodeReader.ProcessorSettings (UseAllCores=false, UseOnlyThisCoresCount=1, MaxAdditionalAllowedThreads=0); save decoded text to a local file.
// Tags: barcode decoding, png, allsupportedtypes, barcodereader, processorsettings, singlethreaded, output text file, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a PNG image, decoding all supported barcode types,
/// and writing the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures processor settings, reads barcodes,
    /// and saves the results.
    /// </summary>
    static void Main()
    {
        // Define input PNG file path (adjust as needed)
        string inputPath = "input.png";

        // Define output text file path for decoded barcode values
        string outputPath = "decoded.txt";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure the BarCodeReader to use a single core (no additional threads)
        BarCodeReader.ProcessorSettings.UseAllCores = false;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 1;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 0;

        // Initialize the reader with the image and request decoding of all supported types
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.AllSupportedTypes))
        {
            // Perform barcode detection and retrieve results
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were found, write an empty file and exit
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcodes detected.");
                File.WriteAllText(outputPath, string.Empty);
                return;
            }

            // Write each decoded barcode text to the output file, one per line
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }

            // Inform the user of the successful operation
            Console.WriteLine($"Decoded {results.Length} barcode(s). Output written to {outputPath}");
        }
    }
}