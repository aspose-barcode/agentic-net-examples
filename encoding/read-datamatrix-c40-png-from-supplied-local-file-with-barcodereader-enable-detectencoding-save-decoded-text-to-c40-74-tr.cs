// Title: Read DataMatrix C40 PNG and save decoded text
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to decode a DataMatrix barcode encoded with C40 scheme from a PNG file and write the extracted text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to configure BarCodeReader settings such as DetectEncoding for DataMatrix symbology. Developers commonly use these APIs to read various barcode types from images, adjust decoding options, and process the resulting text for storage or further analysis.
// Prompt: Read the DataMatrix C40 PNG from a supplied local file with BarCodeReader, enable DetectEncoding, save decoded text to c40_74_true.txt.
// Tags: datamatrix, c40, barcode recognition, decode, aspose.barcode, file io

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a DataMatrix barcode (C40 encoding) from a PNG file,
/// enables automatic encoding detection, and writes the decoded text to an output file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "datamatrix_c40.png";
        string outputPath = "c40_74_true.txt";

        // Verify that the input image exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Initialize the barcode reader for DataMatrix symbology using the input file.
        using (var reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
        {
            // Enable automatic detection of the barcode's character encoding.
            reader.BarcodeSettings.DetectEncoding = true;

            // Perform the barcode reading operation; may return multiple results.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded text line to the specified output file.
            using (var writer = new StreamWriter(outputPath, false))
            {
                foreach (var result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }
        }
    }
}