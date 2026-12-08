// Title: Checksum Visibility Toggle Test for Code128 Barcode
// Description: Demonstrates generating a Code128 barcode with and without the checksum digit displayed, then verifies that the rendered images differ.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to control checksum calculation and visibility using the BarcodeGenerator class. Developers often need to enable checksums for data integrity and optionally show the checksum digit in the output image. The example shows typical use of EncodeTypes, BarcodeGenerator.Parameters.Barcode properties, and image comparison for unit testing.
// Prompt: Write a unit test confirming the checksum visibility property correctly toggles rendering of the checksum digit.
// Tags: code128, checksum, barcode, generation, unit-test, aspose.barcode, image-comparison

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates Code128 barcodes with and without checksum visibility,
/// then validates that the images differ, confirming the checksum rendering toggle.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates temporary barcode images, compares them, and reports the test result.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for test artifacts
        string tempDir = Path.Combine(Path.GetTempPath(), "ChecksumTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define barcode data and output file paths
        string codeText = "ABC123";
        string fileWithoutChecksum = Path.Combine(tempDir, "code128_no_checksum.png");
        string fileWithChecksum = Path.Combine(tempDir, "code128_with_checksum.png");

        // Generate barcode without displaying the checksum digit
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;
            generator.Parameters.Barcode.ChecksumAlwaysShow = false;
            generator.Save(fileWithoutChecksum, BarCodeImageFormat.Png);
        }

        // Generate barcode with the checksum digit displayed
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;
            generator.Parameters.Barcode.ChecksumAlwaysShow = true;
            generator.Save(fileWithChecksum, BarCodeImageFormat.Png);
        }

        // Compare the two images byte‑by‑byte to verify they differ
        bool testPassed = false;
        if (File.Exists(fileWithoutChecksum) && File.Exists(fileWithChecksum))
        {
            byte[] img1 = File.ReadAllBytes(fileWithoutChecksum);
            byte[] img2 = File.ReadAllBytes(fileWithChecksum);

            // Quick length check before detailed comparison
            if (img1.Length != img2.Length)
            {
                testPassed = true;
            }
            else
            {
                for (int i = 0; i < img1.Length; i++)
                {
                    if (img1[i] != img2[i])
                    {
                        testPassed = true;
                        break;
                    }
                }
            }
        }

        // Output test result
        if (testPassed)
        {
            Console.WriteLine("PASSED: Checksum visibility toggles rendering.");
        }
        else
        {
            Console.WriteLine("FAILED: Images are identical; checksum visibility may not be applied.");
        }

        // Cleanup temporary files and directory
        try
        {
            if (File.Exists(fileWithoutChecksum)) File.Delete(fileWithoutChecksum);
            if (File.Exists(fileWithChecksum)) File.Delete(fileWithChecksum);
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir);
        }
        catch
        {
            // Ignored – cleanup failures should not affect the test outcome
        }
    }
}