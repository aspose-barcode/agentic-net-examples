// Title: Read Code39 barcode with checksum validation and save decoded text
// Description: Demonstrates reading a Code39 barcode image with checksum validation enabled and writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It shows how to use BarcodeGenerator to create a barcode, BarCodeReader to decode it, and how to configure checksum validation. Typical use cases include validating scanned barcodes in inventory systems or point‑of‑sale applications where data integrity is critical. Developers often need to generate barcodes, read them with specific settings, and persist the results.
// Prompt: Read a Code39 barcode image with checksum validation On and save decoded text to a file.
// Tags: code39, barcode, checksum, read, save, textfile, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code39 barcode (if missing), reads it with checksum validation,
/// and saves the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define paths for the barcode image and the output text file.
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "code39.png");
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "decoded.txt");

        // ------------------------------------------------------------
        // Generate a Code39 barcode image if it does not already exist.
        // ------------------------------------------------------------
        if (!File.Exists(imagePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "123456"))
            {
                // Enable checksum generation for the barcode.
                generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;
                // Save the generated barcode as a PNG image.
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // ------------------------------------------------------------
        // Verify the barcode image file exists before attempting to read it.
        // ------------------------------------------------------------
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Barcode image not found: {imagePath}");
            return;
        }

        // ------------------------------------------------------------
        // Read the barcode with checksum validation turned on.
        // ------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code39))
        {
            // Enable checksum validation for the reading operation.
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;

            string decodedText = string.Empty;

            // Iterate through detected barcodes (expecting only one).
            foreach (var result in reader.ReadBarCodes())
            {
                decodedText = result.CodeText;
                Console.WriteLine($"Decoded CodeText: {decodedText}");
                break; // Stop after the first barcode.
            }

            // ------------------------------------------------------------
            // Save the decoded text to a file.
            // ------------------------------------------------------------
            try
            {
                File.WriteAllText(outputPath, decodedText);
                Console.WriteLine($"Decoded text saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write decoded text: {ex.Message}");
            }
        }
    }
}