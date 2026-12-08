// Title: Hide Code 39 checksum digit and verify barcode data
// Description: Demonstrates how to generate a Code 39 barcode with the checksum digit hidden and then verify that the decoded text matches the original data without the checksum.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to configure barcode parameters (e.g., disabling checksum display) and BarCodeReader to decode and validate the result. Developers working with barcode creation, especially when checksum handling is required, commonly use these APIs to control visual output and ensure data integrity.
// Prompt: Configure BarcodeParameters to hide the checksum digit for Code 39 and verify the data excludes it.
// Tags: code39, checksum, hide-checksum, barcode-generation, barcode-recognition, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Generates a Code 39 barcode with the checksum digit hidden, saves it as PNG,
/// then reads the barcode back to verify that the decoded text matches the original data.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes barcode generation, saving, and verification.
    /// </summary>
    static void Main()
    {
        // Sample data without checksum
        string data = "CODE39DATA";

        // Prepare output file path in the temporary directory
        string outputPath = Path.Combine(Path.GetTempPath(), "code39_no_checksum.png");

        // Generate Code 39 barcode with checksum disabled and hidden
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, data))
        {
            // Disable checksum calculation
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;
            // Ensure the checksum digit is not displayed in the image
            generator.Parameters.Barcode.ChecksumAlwaysShow = false;
            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Read the generated barcode and verify the decoded text matches the original data
        using (var reader = new BarCodeReader(outputPath, DecodeType.Code39))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Decoded text: {result.CodeText}");
                if (result.CodeText == data)
                {
                    Console.WriteLine("Verification succeeded: decoded data matches original (checksum hidden).");
                }
                else
                {
                    Console.WriteLine("Verification failed: decoded data does not match original.");
                }
            }
        }
    }
}