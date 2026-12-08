// Title: Decode a Code39 barcode with default checksum validation and save result to a text file
// Description: Demonstrates generating a Code39 barcode without checksum, reading it using default checksum validation, and writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to use BarcodeGenerator to create a barcode, configure checksum settings, and employ BarCodeReader with DecodeType to recognize the barcode. Developers often need to generate barcodes for labeling and later decode them in applications such as inventory tracking, where handling checksum validation is essential.
// Prompt: Read a supplied Code39 PNG barcode generated with disabled checksum settings using ChecksumValidation.Default, and save decoded data to a text file.
// Tags: code39, checksum, barcode generation, barcode recognition, text output, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code39 barcode without checksum, reading it with default checksum validation,
/// and saving the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it, and writes the decoded value to a text file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary working folder
        string tempFolder = Path.Combine(Path.GetTempPath(), "Code39Demo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated image and the output text file
        string imagePath = Path.Combine(tempFolder, "code39.png");
        string outputPath = Path.Combine(tempFolder, "decoded.txt");

        // Generate a Code39 barcode with checksum disabled
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "ABC-123"))
        {
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode using default checksum validation settings
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code39))
        {
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

            BarCodeResult[] results = reader.ReadBarCodes();

            // Ensure at least one barcode was detected
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Extract the decoded text from the first result and write it to a file
            string decodedText = results[0].CodeText ?? string.Empty;
            File.WriteAllText(outputPath, decodedText);
            Console.WriteLine($"Decoded text saved to: {outputPath}");
        }
    }
}