// Title: Codabar Barcode Generation with Mod16 Checksum and Validation
// Description: Demonstrates how to generate a Codabar barcode using the Mod16 checksum mode, save it as PNG, and then read it back to validate the checksum.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them. Typical scenarios include inventory tracking, shipping labels, and point‑of‑sale systems where checksum validation ensures data integrity. Developers often need to configure checksum modes, customize barcode appearance, and verify correctness after generation.
// Prompt: Configure barcode to use Mod16 checksum mode and validate the checksum after generation.
// Tags: codabar, checksum, mod16, barcode generation, barcode recognition, aspose.barcode, png, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Codabar barcode with Mod16 checksum,
/// saves it to a PNG file, and validates the checksum by reading the barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode creation, saving, reading, and cleanup.
    /// </summary>
    static void Main()
    {
        // Create a temporary directory to store the generated barcode image
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "CodabarMod16.png");

        // ------------------------------------------------------------
        // Generate Codabar barcode with Mod16 checksum
        // ------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Codabar, "12345"))
        {
            // Set visual parameters
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Enable checksum calculation
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;

            // Configure Mod16 checksum mode and start/stop symbols
            generator.Parameters.Barcode.Codabar.ChecksumMode = CodabarChecksumMode.Mod16;
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.A;

            // Save the barcode image as PNG
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Validate checksum by reading the generated barcode
        // ------------------------------------------------------------
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to generate barcode image.");
            return;
        }

        BaseDecodeType decodeType = DecodeType.Codabar;
        using (BarCodeReader reader = new BarCodeReader(barcodePath, decodeType))
        {
            // Turn on checksum validation during decoding
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;

            bool found = false;
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
                found = true;
            }

            if (found)
                Console.WriteLine("Checksum validation succeeded.");
            else
                Console.WriteLine("Checksum validation failed or barcode not recognized.");
        }

        // ------------------------------------------------------------
        // Clean up temporary files and directory
        // ------------------------------------------------------------
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempDir, true);
        }
        catch
        {
            // Suppress any cleanup exceptions
        }
    }
}