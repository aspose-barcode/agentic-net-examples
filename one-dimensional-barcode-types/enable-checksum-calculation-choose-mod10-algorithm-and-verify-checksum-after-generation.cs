// Title: Codabar Barcode Generation with Mod10 Checksum and Verification
// Description: Demonstrates how to generate a Codabar barcode with checksum enabled using the Mod10 algorithm, save it as PNG, and then read it back to verify the checksum.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows how to use BarcodeGenerator to configure checksum settings for Codabar symbology, and how to employ BarCodeReader with checksum validation to read and verify the generated barcode. Developers working with one‑dimensional barcodes often need to enable and validate checksums to ensure data integrity, making this pattern useful for inventory, shipping, and point‑of‑sale applications.
// Prompt: Enable checksum calculation, choose Mod10 algorithm, and verify the checksum after generation.
// Tags: codabar, checksum, mod10, barcode generation, barcode recognition, aspose.barcode, png, .net

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates Codabar barcode generation with Mod10 checksum and verification using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// Generates a barcode, saves it, reads it back, and validates the checksum.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "CodabarChecksumDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define the output file path and the barcode text
        string barcodePath = Path.Combine(tempDir, "codabar_mod10.png");
        string codeText = "-12345-";

        // Generate Codabar barcode with checksum enabled and Mod10 algorithm
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Codabar, codeText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2;                     // Set barcode module size
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes; // Enable checksum calculation
            generator.Parameters.Barcode.Codabar.ChecksumMode = CodabarChecksumMode.Mod10; // Choose Mod10 algorithm
            generator.Save(barcodePath, BarCodeImageFormat.Png);                    // Save as PNG image
        }

        Console.WriteLine($"Barcode saved to: {barcodePath}");

        // Read the generated barcode and verify the checksum
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.Codabar))
        {
            reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On; // Enable checksum validation during reading
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Code Type: {result.CodeTypeName}");
                Console.WriteLine($"Code Text: {result.CodeText}");

                // Output extended OneD data if available (value and checksum)
                if (result.Extended?.OneD != null)
                {
                    Console.WriteLine($"Value: {result.Extended.OneD.Value}");
                    Console.WriteLine($"Checksum: {result.Extended.OneD.CheckSum}");
                }
                else
                {
                    Console.WriteLine("No OneD extended data available.");
                }
            }
        }

        // Clean up temporary files and directory
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            Directory.Delete(tempDir, true);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}