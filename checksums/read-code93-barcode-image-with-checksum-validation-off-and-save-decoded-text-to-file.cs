// Title: Read Code93 barcode with checksum validation disabled and save result
// Description: Demonstrates generating a Code93 barcode, disabling checksum validation during recognition, and writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader with BarcodeSettings to control checksum validation. Developers often need to generate barcodes for testing and then read them while customizing validation rules, such as turning off checksum checks for legacy data.
// Prompt: Read a Code93 barcode image with checksum validation Off and save decoded text to a file.
// Tags: code93, checksumvalidation, barcode generation, barcode recognition, file output, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a Code93 barcode, reads it with checksum validation turned off,
/// and saves the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Create a unique temporary folder to store the barcode image and output file
        string tempFolder = Path.Combine(Path.GetTempPath(), "Code93Sample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated image and the decoded text file
        string imagePath = Path.Combine(tempFolder, "code93.png");
        string outputPath = Path.Combine(tempFolder, "decoded.txt");

        // Generate a Code93 barcode image with the text "ABC123"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code93, "ABC123"))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            // Save the barcode as a PNG file
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode from the image with checksum validation turned off
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code93))
        {
            // Disable checksum validation (useful for legacy or intentionally malformed barcodes)
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

            // Perform the recognition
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
                Console.WriteLine("No barcode detected in the image.");
            }
        }
    }
}