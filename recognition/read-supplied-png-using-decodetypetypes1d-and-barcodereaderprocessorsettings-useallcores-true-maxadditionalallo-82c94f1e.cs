// Title: Decode 1D barcode from PNG and save result to text file
// Description: Demonstrates how to read a PNG image, decode 1D barcodes using Aspose.BarCode, and write the extracted text to a local file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of BarCodeReader with ProcessorSettings for multithreaded decoding. Typical use cases include batch processing of scanned documents, inventory management, and automated data extraction where developers need fast, parallel barcode decoding using the DecodeType.Types1D enumeration and related API classes.
// Prompt: Read a supplied PNG using DecodeType.Types1D and BarCodeReader.ProcessorSettings (UseAllCores=true, MaxAdditionalAllowedThreads=2); save decoded text to a local file.
// Tags: barcode, 1d, decode, aspose.barcode, barcodereader, file-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a PNG image, decodes the first detected 1D barcode,
/// and saves the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string inputPath = "sample.png";
        string outputPath = "decoded.txt";

        // Verify that the input PNG exists before attempting to read it
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Configure multithreaded processing: use all CPU cores and allow up to 2 extra threads
        BarCodeReader.ProcessorSettings.UseAllCores = true;
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 2;

        // Set decode type to include all 1D barcode symbologies
        BaseDecodeType decodeType = DecodeType.Types1D;

        // Initialize the barcode reader with the image file and specified decode type
        using (BarCodeReader reader = new BarCodeReader(inputPath, decodeType))
        {
            // Perform the decoding operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // If at least one barcode was detected and contains text, write it to the output file
            if (results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText))
            {
                string decodedText = results[0].CodeText;
                File.WriteAllText(outputPath, decodedText);
                Console.WriteLine($"Decoded text saved to {outputPath}");
            }
            else
            {
                Console.WriteLine("No barcode detected or decoded text is empty.");
            }
        }
    }
}