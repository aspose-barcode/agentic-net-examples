// Title: Read DataMatrix barcode from PNG and save decoded text
// Description: Demonstrates using Aspose.BarCode's BarCodeReader to decode a DataMatrix image file and write the extracted text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode reading category, showcasing how to configure BarCodeReader settings such as DetectEncoding, decode a specific symbology (DataMatrix), and handle the result. Developers working with barcode scanning, data extraction, and file output can use this pattern for automated processing pipelines.
// Prompt: Read the DataMatrix PNG from a supplied local file with BarCodeReader, enable DetectEncoding, write decoded text to dm98.txt.
// Tags: datamatrix, barcode, reading, detectencoding, file-io, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a DataMatrix barcode from a PNG file,
/// enables encoding detection, and writes the decoded text to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input image path and output text file path
        string imagePath = "datamatrix.png";
        string outputPath = "dm98.txt";

        // Verify that the input image file exists
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        // Initialize BarCodeReader for DataMatrix symbology
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.DataMatrix))
        {
            // Enable automatic detection of character encoding
            reader.BarcodeSettings.DetectEncoding = true;

            // Read all barcodes found in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Check if any barcode was detected
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Extract the decoded text from the first result
            string decodedText = results[0].CodeText ?? string.Empty;

            // Write the decoded text to the output file
            File.WriteAllText(outputPath, decodedText);
            Console.WriteLine($"Decoded text written to {outputPath}");
        }
    }
}