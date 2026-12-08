// Title: Read Code 39 barcode with checksum validation enabled
// Description: Demonstrates generating a Code 39 barcode with checksum enabled, then reading it while validating the checksum.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It shows how to use BarcodeGenerator to create a barcode, configure optional symbology settings such as checksum, and then employ BarCodeReader with BarcodeSettings.ChecksumValidation to ensure data integrity. Developers working with 1D symbologies like Code 39 often need to enable checksum validation to detect transcription errors.
// Prompt: Configure BarcodeSettings.ChecksumValidation to On for optional symbologies like Code 39 before reading.
// Tags: code39, checksum, barcode, generation, recognition, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Generates a Code 39 barcode with checksum enabled, reads it back with checksum validation,
/// and cleans up the temporary image file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes barcode generation, reading, and cleanup.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Prepare a temporary file path for the barcode image.
        // ------------------------------------------------------------
        string tempPath = Path.GetTempPath();
        string imageFile = Path.Combine(tempPath, "code39.png");

        // ------------------------------------------------------------
        // Generate a Code 39 barcode with checksum enabled.
        // ------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code39, "123456"))
        {
            // Set the X‑dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Enable checksum calculation for the barcode.
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Save the generated barcode as a PNG image.
            generator.Save(imageFile, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Read the barcode image with checksum validation turned on.
        // ------------------------------------------------------------
        using (BarCodeReader reader = new BarCodeReader(imageFile, DecodeType.Code39))
        {
            // Activate checksum validation for optional symbologies.
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;

            // Iterate through all detected barcodes (only one expected here).
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
                Console.WriteLine($"1D Value: {result.Extended.OneD.Value}");
                Console.WriteLine($"1D CheckSum: {result.Extended.OneD.CheckSum}");
            }
        }

        // ------------------------------------------------------------
        // Clean up the temporary image file.
        // ------------------------------------------------------------
        if (File.Exists(imageFile))
        {
            try
            {
                File.Delete(imageFile);
            }
            catch
            {
                // Ignore any cleanup errors to avoid breaking the example flow.
            }
        }
    }
}