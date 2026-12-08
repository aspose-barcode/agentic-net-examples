// Title: Read BMP Code128 barcode with checksum validation and save decoded text
// Description: Demonstrates reading a Code128 barcode from a BMP image, enforcing checksum validation, and writing the decoded data to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition and generation category. It showcases the use of BarcodeGenerator for creating sample barcodes, BarCodeReader for decoding, and the ChecksumValidation setting to ensure data integrity. Developers working with barcode scanning, validation, and file output commonly use these APIs to integrate barcode processing into .NET applications.
// Prompt: Read a BMP Code128 barcode, enforce checksum validation, and save decoded data to a file.
// Tags: code128, barcode, read, checksum, bmp, file-output, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a BMP image containing a Code128 barcode,
/// reads the barcode with checksum validation enabled, and saves the decoded
/// text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define temporary directory and file paths for the sample image and output text.
        string tempDir = Path.Combine(Path.GetTempPath(), "Code128Sample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string imagePath = Path.Combine(tempDir, "code128.bmp");
        string outputPath = Path.Combine(tempDir, "decoded.txt");

        // Generate a sample Code128 BMP image if it does not already exist.
        if (!File.Exists(imagePath))
        {
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 2;
                generator.Save(imagePath, BarCodeImageFormat.Bmp);
            }
        }

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Read the barcode from the BMP image with checksum validation enforced.
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;

            BarCodeResult[] results = reader.ReadBarCodes();

            // If a valid barcode is found, write the decoded text to the output file.
            if (results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText))
            {
                string decodedText = results[0].CodeText;
                File.WriteAllText(outputPath, decodedText);
                Console.WriteLine($"Decoded text saved to: {outputPath}");
                Console.WriteLine($"Decoded text: {decodedText}");
            }
            else
            {
                Console.WriteLine("No valid Code128 barcode detected or checksum failed.");
            }
        }
    }
}