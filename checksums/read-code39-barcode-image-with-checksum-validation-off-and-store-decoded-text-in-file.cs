// Title: Read Code39 barcode with checksum validation disabled and save result to file
// Description: This example generates a Code39 barcode image, reads it with checksum validation turned off, and writes the decoded text to a file.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition for Code39 symbology. Shows how to create a barcode using BarcodeGenerator, configure BarCodeReader settings (e.g., disabling checksum validation), and process the decoded result. Useful for developers needing to extract data from barcodes without strict checksum enforcement, a common scenario in legacy systems or when checksum data is optional.
// Prompt: Read a Code39 barcode image with checksum validation Off and store decoded text in a file.
// Tags: code39, checksum, barcode reading, file output, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a Code39 barcode with checksum validation disabled and saving the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it, and writes the decoded text.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the barcode image and output file
        string tempFolder = Path.Combine(Path.GetTempPath(), "Code39Demo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the barcode image and the decoded text file
        string imagePath = Path.Combine(tempFolder, "code39.png");
        string outputPath = Path.Combine(tempFolder, "decoded.txt");

        // Generate a Code39 barcode image with the text "HELLO123"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "HELLO123"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Initialize a barcode reader for Code39 and disable checksum validation
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code39))
        {
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Off;

            // Read all barcodes found in the image (there should be only one)
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Extract the decoded text, handling possible null values
                string decodedText = result.CodeText ?? string.Empty;

                // Write the decoded text to the output file
                File.WriteAllText(outputPath, decodedText);
                Console.WriteLine($"Decoded text saved to: {outputPath}");
            }
        }
    }
}