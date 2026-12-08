// Title: Read PNG Code128 barcode with checksum validation and save decoded text
// Description: Demonstrates generating a Code128 barcode, reading it from a PNG file while enforcing checksum validation, and writing the decoded value to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to use BarCodeGenerator, BarCodeReader, and related settings such as ChecksumValidation. Typical use cases include validating scanned barcodes in inventory systems, ensuring data integrity, and persisting decoded information. Developers often need to generate barcodes, read them from images, enforce checksum rules, and export results for further processing.
// Prompt: Read a PNG Code128 barcode, enforce checksum validation, and save decoded data to a file.
// Tags: code128, barcode, read, checksum, png, file-output, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating, reading, and validating a Code128 barcode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a temporary barcode image, reads it with checksum validation, and writes the decoded text to a file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "Code128Demo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated PNG image and the output text file
        string imagePath = Path.Combine(tempFolder, "code128.png");
        string outputPath = Path.Combine(tempFolder, "decoded.txt");

        // Sample data to encode in the Code128 barcode
        string codeText = "1234567890";

        // Generate a Code128 barcode image and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Set up a reader to decode Code128 barcodes from the PNG file
        BaseDecodeType decodeType = DecodeType.Code128;
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            // Enforce checksum validation during decoding
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;

            // Attempt to read barcodes from the image
            BarCodeResult[] results = reader.ReadBarCodes();
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected or checksum validation failed.");
                return;
            }

            // Extract the decoded text from the first result
            string decodedText = results[0].CodeText ?? string.Empty;

            // Write the decoded text to the output file
            File.WriteAllText(outputPath, decodedText);

            // Inform the user of the successful operation
            Console.WriteLine($"Decoded text saved to: {outputPath}");
            Console.WriteLine($"Decoded text: {decodedText}");
        }
    }
}