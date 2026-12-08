// Title: Read DataMatrix barcode from PNG and save decoded text
// Description: Demonstrates using Aspose.BarCode.BarCodeReader to read a DataMatrix barcode from a PNG file, enable encoding detection, and write the decoded text to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It shows how to configure BarCodeReader, set detection options such as DetectEncoding, and process multiple barcode results. Developers working with barcode scanning, data extraction, and file I/O commonly use these APIs to integrate barcode reading into .NET applications.
// Prompt: Read the DataMatrix PNG from a supplied local file with BarCodeReader, enable DetectEncoding, write decoded text to dm50.txt.
// Tags: datamatrix, barcode, reading, detection, encoding, file-io, aspose.barcode, c#

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a DataMatrix barcode from a PNG file,
/// enables encoding detection, and writes the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input PNG file containing the DataMatrix barcode and output text file path.
        string inputPath = "datamatrix.png";
        string outputPath = "dm50.txt";

        // Verify that the input file exists before attempting to read.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Initialize BarCodeReader for DataMatrix decoding.
            using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
            {
                // Enable automatic detection of the barcode's character encoding.
                reader.BarcodeSettings.DetectEncoding = true;

                // Collect decoded texts from all detected barcodes.
                List<string> decodedTexts = new List<string>();

                // Iterate through each barcode result returned by the reader.
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    decodedTexts.Add(result.CodeText);
                }

                // Write all decoded texts to the specified output file.
                File.WriteAllLines(outputPath, decodedTexts);
                Console.WriteLine($"Decoded text written to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}