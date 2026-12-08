// Title: Read Code11 barcode with checksum validation and save decoded text
// Description: Demonstrates reading a Code11 PNG barcode using Aspose.BarCode with default checksum validation and writing the decoded data to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing the use of BarCodeReader, DecodeType, and BarcodeSettings.ChecksumValidation. Typical scenarios include extracting data from scanned Code11 barcodes in inventory or logistics applications, where developers need to validate checksums and persist decoded information.
// Prompt: Read a supplied Code11 PNG barcode generated with enabled checksum settings using ChecksumValidation.Default, and save decoded data to a text file.
// Tags: code11, barcode, read, checksum, text file, aspose.barcode, decoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a Code11 barcode from a PNG file,
/// validates its checksum using the default settings, and writes the decoded text to an output file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define input PNG file containing the Code11 barcode and the output text file path.
        string inputPath = "Code11.png";
        string outputPath = "decoded.txt";

        // Verify that the input file exists before attempting to read it.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Initialize the barcode reader for Code11 symbology.
            using (var reader = new BarCodeReader(inputPath, DecodeType.Code11))
            {
                // Set checksum validation to the default behavior.
                reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

                // Attempt to read all barcodes present in the image.
                var results = reader.ReadBarCodes();

                // If no barcodes were detected, write an empty file and inform the user.
                if (results.Length == 0)
                {
                    Console.WriteLine("No barcode detected.");
                    File.WriteAllText(outputPath, string.Empty);
                    return;
                }

                // Write each decoded barcode text to the output file, one per line.
                using (var writer = new StreamWriter(outputPath, false))
                {
                    foreach (var result in results)
                    {
                        writer.WriteLine(result.CodeText);
                    }
                }

                // Inform the user that the operation succeeded.
                Console.WriteLine($"Decoded data saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}