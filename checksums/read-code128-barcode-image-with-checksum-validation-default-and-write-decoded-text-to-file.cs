// Title: Read Code128 barcode with checksum validation and save decoded text
// Description: Demonstrates generating a Code128 barcode, reading it with default checksum validation, and writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition and generation category. It shows how to use BarcodeGenerator to create a barcode image and BarCodeReader with BarcodeSettings.ChecksumValidation to decode it. Typical use cases include validating scanned barcodes in inventory or shipping systems, where developers need to ensure checksum integrity and persist decoded values.
// Prompt: Read a Code128 barcode image with checksum validation Default and write decoded text to a file.
// Tags: code128, barcode, checksum, decoding, file-output, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a Code128 barcode, reading it with default checksum validation,
/// and writing the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary folder, generates a barcode image,
    /// reads it with checksum validation, and saves the decoded text.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "Code128Sample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the barcode image and the output text file
        string imagePath = Path.Combine(tempFolder, "code128.png");
        string outputPath = Path.Combine(tempFolder, "decoded.txt");

        // Generate a Code128 barcode image with sample data
        BaseEncodeType encodeType = EncodeTypes.Code128;
        using (BarcodeGenerator generator = new BarcodeGenerator(encodeType, "Test12345"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify the image file exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Barcode image not found: " + imagePath);
            return;
        }

        // Read the barcode using default checksum validation
        BaseDecodeType decodeType = DecodeType.Code128;
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            // Set checksum validation mode to Default
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

            // Perform the read operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // If no barcodes were detected, inform the user and exit
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Write each decoded text to the output file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }

            Console.WriteLine("Decoded text written to: " + outputPath);
        }
    }
}