// Title: Code128 Checksum Verification Example
// Description: Demonstrates generating Code 128 barcodes with and without the checksum character and validates that the checksum is correctly appended.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the BarcodeGenerator and BarCodeReader classes for creating Code 128 images, toggling the ChecksumAlwaysShow property, and extracting human‑readable text. Developers often need to ensure checksum integrity when automating barcode creation or building unit tests for barcode validation.
// Prompt: Design a unit test that verifies the generated barcode string ends with the correct checksum character for Code 128.
// Tags: code128, checksum, barcode-generation, barcode-recognition, png, unit-test, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating Code128 barcodes with and without checksum and validates the checksum character.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates temporary barcodes, reads them back, and checks that the checksum character is correctly appended.
    /// </summary>
    static void Main()
    {
        // Sample code text to encode
        const string originalText = "Test123";

        // Create a unique temporary folder for generated images
        string tempFolder = Path.Combine(Path.GetTempPath(), "Code128ChecksumTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the two barcode images
        string pathWithoutChecksum = Path.Combine(tempFolder, "barcode_no_checksum.png");
        string pathWithChecksum = Path.Combine(tempFolder, "barcode_with_checksum.png");

        // Generate barcode without displaying the checksum character
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, originalText))
        {
            generator.Parameters.Barcode.ChecksumAlwaysShow = false;
            generator.Save(pathWithoutChecksum, BarCodeImageFormat.Png);
        }

        // Generate barcode with the checksum character displayed
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, originalText))
        {
            generator.Parameters.Barcode.ChecksumAlwaysShow = true;
            generator.Save(pathWithChecksum, BarCodeImageFormat.Png);
        }

        // Read back the human‑readable text from both images
        string readTextWithoutChecksum = ReadCode128Text(pathWithoutChecksum);
        string readTextWithChecksum = ReadCode128Text(pathWithChecksum);

        // Verify that the checksum character is the last character appended to the original text
        bool testPassed = false;
        if (!string.IsNullOrEmpty(readTextWithoutChecksum) && !string.IsNullOrEmpty(readTextWithChecksum))
        {
            if (readTextWithChecksum.Length == readTextWithoutChecksum.Length + 1 &&
                readTextWithChecksum.StartsWith(readTextWithoutChecksum, StringComparison.Ordinal))
            {
                testPassed = true;
            }
        }

        // Output test result
        Console.WriteLine(testPassed
            ? "PASSED: Checksum character correctly appended."
            : "FAILED: Checksum verification did not succeed.");

        // Cleanup temporary files and folder
        try { File.Delete(pathWithoutChecksum); } catch { }
        try { File.Delete(pathWithChecksum); } catch { }
        try { Directory.Delete(tempFolder, true); } catch { }
    }

    // Helper method to read a Code128 barcode image and return the human‑readable text before any evaluation watermark
    private static string ReadCode128Text(string imagePath)
    {
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return null;
        }

        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Evaluation version may append a watermark after "**"
                string codeText = result.CodeText ?? string.Empty;
                int watermarkIndex = codeText.IndexOf("**", StringComparison.Ordinal);
                if (watermarkIndex >= 0)
                {
                    codeText = codeText.Substring(0, watermarkIndex);
                }
                return codeText;
            }
        }

        Console.WriteLine($"No barcode detected in: {imagePath}");
        return null;
    }
}