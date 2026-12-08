// Title: Read Code11 barcode without checksum validation and save decoded text
// Description: Demonstrates generating a Code11 barcode image, reading it with checksum validation turned off, and writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them. Typical scenarios include automated data capture where checksum validation may be optional, such as legacy systems or custom validation workflows. Developers often need to control checksum settings, handle image files, and persist decoded values.
// Prompt: Read a Code11 barcode image with checksum validation Off and save decoded text to a file.
// Tags: code11, barcode, read, checksum, file, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a Code11 barcode, reads it without checksum validation,
/// and saves the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a temporary working directory
        string tempDir = Path.Combine(Path.GetTempPath(), "Code11Demo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define paths for the generated image and the output text file
        string imagePath = Path.Combine(tempDir, "code11.png");
        string outputPath = Path.Combine(tempDir, "decoded.txt");

        // ------------------------------------------------------------
        // Generate a Code11 barcode image
        // ------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code11, "123456"))
        {
            // Set the X-dimension (module width) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the barcode as a PNG image
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Generated barcode image not found.");
            return;
        }

        // ------------------------------------------------------------
        // Read the barcode with checksum validation turned off
        // ------------------------------------------------------------
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Code11))
        {
            // Disable checksum validation for this read operation
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

            // Perform the read operation
            BarCodeResult[] results = reader.ReadBarCodes();

            if (results.Length > 0)
            {
                // Extract the decoded text (fallback to empty string if null)
                string decodedText = results[0].CodeText ?? string.Empty;

                // Write the decoded text to the output file
                File.WriteAllText(outputPath, decodedText);
                Console.WriteLine($"Decoded text saved to: {outputPath}");
            }
            else
            {
                Console.WriteLine("No barcode detected.");
            }
        }
    }
}