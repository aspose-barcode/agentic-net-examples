// Title: Generate and validate a Code 128 barcode with checksum
// Description: Demonstrates creating a Code 128 barcode with checksum enabled, saving it as PNG, then decoding it to confirm the checksum is correct.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, setting checksum options via Parameters.Barcode.IsChecksumEnabled, and BarCodeReader for decoding with checksum validation. Developers often need to generate barcodes with integrity checks and verify them during scanning, making this pattern common in inventory, shipping, and retail applications.
// Prompt: Generate a Code 128 barcode with checksum enabled, then decode it to validate checksum correctness.
// Tags: code128, checksum, barcode generation, barcode recognition, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a Code 128 barcode with checksum enabled,
/// saving it to a temporary PNG file, decoding it, and verifying the checksum.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode creation, decoding, and cleanup.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "code128.png");

        // Generate a Code128 barcode with checksum enabled and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Aspose1234"))
        {
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Set up a reader to decode the generated barcode; specify the expected symbology
        BaseDecodeType decodeType = DecodeType.Code128;
        using (var reader = new BarCodeReader(barcodePath, decodeType))
        {
            // Ensure checksum validation is active (default is On)
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;

            // Read and output each decoded barcode; successful read implies checksum passed
            foreach (var result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Decoded CodeText: {result.CodeText}");
                Console.WriteLine($"Code Type: {result.CodeTypeName}");
            }
        }

        // Clean up temporary files and folder
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program outcome
        }
    }
}