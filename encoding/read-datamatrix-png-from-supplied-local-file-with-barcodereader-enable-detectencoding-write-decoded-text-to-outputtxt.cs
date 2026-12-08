// Title: Read DataMatrix barcode from PNG and write decoded text to file
// Description: Demonstrates using Aspose.BarCode BarCodeReader to read a DataMatrix image, enable encoding detection, and save the decoded text to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading category. It shows how to configure BarCodeReader, set DetectEncoding, and process multiple barcodes using DecodeType.DataMatrix. Developers working with barcode scanning, data extraction, and file output can use this pattern for DataMatrix and other symbologies.
// Prompt: Read the DataMatrix PNG from a supplied local file with BarCodeReader, enable DetectEncoding, write decoded text to output.txt.
// Tags: datamatrix, barcode, read, decode, output, aspose.barcode, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a DataMatrix barcode from a PNG file,
/// enables encoding detection, and writes the decoded text to an output file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the input PNG file containing the DataMatrix barcode and the output text file.
        string inputPath = "datamatrix.png";
        string outputPath = "output.txt";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        string[] decodedTexts;

        // Initialize BarCodeReader for DataMatrix decoding.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.DataMatrix))
        {
            // Enable automatic detection of the barcode's text encoding.
            reader.BarcodeSettings.DetectEncoding = true;

            // Read all barcodes present in the image.
            var results = reader.ReadBarCodes();

            // Extract the decoded text from each result.
            decodedTexts = new string[results.Length];
            for (int i = 0; i < results.Length; i++)
            {
                decodedTexts[i] = results[i].CodeText;
            }
        }

        // Write the decoded texts to the specified output file.
        try
        {
            File.WriteAllLines(outputPath, decodedTexts);
            Console.WriteLine($"Decoded text written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to write output file: {ex.Message}");
        }
    }
}