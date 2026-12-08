// Title: Read Code11 barcode with checksum disabled and save result to text file
// Description: Demonstrates loading a Code11 PNG barcode, disabling checksum validation, decoding it, and writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showing how to configure BarCodeReader settings such as ChecksumValidation, read specific symbologies (Code11), and handle output. Developers often need to decode barcodes from images while controlling validation behavior, and this snippet illustrates the typical workflow using BarcodeGenerator for test image creation, BarCodeReader for decoding, and file I/O for result storage. Suitable for search queries about reading Code11 barcodes with checksum off.
// Prompt: Read a supplied Code11 PNG barcode generated with enabled checksum settings using ChecksumValidation.Off, and save decoded data to a text file.
// Tags: code11, barcode, decoding, checksumvalidation, file-output, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a Code11 barcode with checksum validation turned off and writing the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a sample barcode if missing, reads it with checksum validation disabled,
    /// and saves the decoded text to a file.
    /// </summary>
    static void Main()
    {
        // Build full paths for the input barcode image and the output text file.
        string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code11.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "decoded.txt");

        // If the barcode image does not exist, generate a simple Code11 barcode for demonstration.
        if (!File.Exists(inputPath))
        {
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code11, "123456"))
            {
                // Set the X-dimension (module width) to 2 pixels for better readability.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                // Save the generated barcode as a PNG file.
                generator.Save(inputPath, BarCodeImageFormat.Png);
            }
        }

        bool decoded = false;

        // Initialize the barcode reader for Code11 symbology.
        using (BarCodeReader reader = new BarCodeReader(inputPath, DecodeType.Code11))
        {
            // Disable checksum validation to allow reading barcodes with checksum errors or disabled checksums.
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

            // Iterate through detected barcodes (expecting only one in this example).
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Write the decoded text to the output file; use empty string if result is null.
                File.WriteAllText(outputPath, result.CodeText ?? string.Empty);
                decoded = true;
                break; // Stop after the first successful read.
            }
        }

        // If no barcode was decoded, create an empty output file.
        if (!decoded)
        {
            File.WriteAllText(outputPath, string.Empty);
        }
    }
}