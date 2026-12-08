// Title: Read Code93 barcode with checksum validation and save decoded text
// Description: Demonstrates reading a Code93 barcode image, validating its checksum using the default mode, and writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition and generation category. It showcases the use of BarcodeGenerator to create a barcode, BarCodeReader with BarcodeSettings.ChecksumValidation to validate and decode the image, and standard file I/O to persist results. Developers working with barcode scanning, data extraction, and automated processing often need to generate test barcodes, read them with checksum verification, and store decoded values for downstream workflows.
// Prompt: Read a Code93 barcode image with checksum validation Default and write decoded text to a file.
// Tags: code93, barcode, read, checksum, file-output, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a Code93 barcode, reads it with checksum validation,
/// and writes the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "Code93Demo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated barcode image and the output text file
        string imagePath = Path.Combine(tempFolder, "code93.png");
        string outputPath = Path.Combine(tempFolder, "decoded.txt");

        // Generate a sample Code93 barcode image containing the text "ABC123"
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code93, "ABC123"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Barcode image not found: " + imagePath);
            return;
        }

        // Set up the reader to decode Code93 barcodes
        BaseDecodeType decodeType = DecodeType.Code93;
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            // Enable default checksum validation (the reader will validate if a checksum is present)
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.Default;

            // Accumulate decoded text from all detected barcodes
            string decodedText = string.Empty;
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                decodedText += result.CodeText + Environment.NewLine;
            }

            // Write the accumulated decoded text to the output file
            File.WriteAllText(outputPath, decodedText);
        }

        // Inform the user where the decoded text was saved
        Console.WriteLine("Decoded text written to: " + outputPath);
    }
}