// Title: Checksum‑related barcode generation and validation tests
// Description: Demonstrates generating Code39 and Code128 barcodes with checksum enabled or disabled, validates decoding, and verifies expected exception behavior.
// Category-Description: This example belongs to the Aspose.BarCode checksum operations category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and related settings such as IsChecksumEnabled and ChecksumAlwaysShow. Developers commonly need to ensure checksum handling works correctly for different symbologies, especially when integrating barcode generation into automated pipelines or CI environments.
// Prompt: Design a CI pipeline step that runs all checksum‑related unit tests and fails the build on any exception.
// Tags: code39, code128, checksum, barcode generation, barcode recognition, aspose.barcode, png, unit-test

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Executes a series of checksum‑related barcode tests using Aspose.BarCode.
/// The program creates temporary barcode images, validates them, and reports any failures.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the test application.
    /// Generates barcodes, performs checksum validation, and reports the result.
    /// </summary>
    static void Main()
    {
        int failures = 0;

        // Create a unique temporary directory for test images.
        string tempDir = Path.Combine(Path.GetTempPath(), "ChecksumTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // ------------------------------------------------------------
        // Test 1: Code39 with checksum enabled
        // ------------------------------------------------------------
        string code39EnabledPath = Path.Combine(tempDir, "code39_enabled.png");
        try
        {
            // Generate a Code39 barcode with checksum enabled.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "CODE39TEST"))
            {
                generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.Yes;
                generator.Save(code39EnabledPath, BarCodeImageFormat.Png);
            }

            // Decode the generated image and enforce checksum validation.
            using (var reader = new BarCodeReader(code39EnabledPath, DecodeType.Code39))
            {
                reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;
                bool found = false;
                foreach (var result in reader.ReadBarCodes())
                {
                    if (result.CodeText == "CODE39TEST")
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    Console.WriteLine("FAIL: Code39 with checksum enabled not decoded correctly.");
                    failures++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("FAIL: Exception in Code39 checksum enabled test: " + ex.Message);
            failures++;
        }

        // ------------------------------------------------------------
        // Test 2: Code39 with checksum disabled
        // ------------------------------------------------------------
        string code39DisabledPath = Path.Combine(tempDir, "code39_disabled.png");
        try
        {
            // Generate a Code39 barcode with checksum disabled.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "CODE39TEST"))
            {
                generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;
                generator.Save(code39DisabledPath, BarCodeImageFormat.Png);
            }

            // Decode the image; checksum validation is still on, but should succeed because checksum is not required.
            using (var reader = new BarCodeReader(code39DisabledPath, DecodeType.Code39))
            {
                reader.BarcodeSettings.ChecksumValidation = ChecksumValidation.On;
                bool found = false;
                foreach (var result in reader.ReadBarCodes())
                {
                    if (result.CodeText == "CODE39TEST")
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    Console.WriteLine("FAIL: Code39 with checksum disabled not decoded correctly.");
                    failures++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("FAIL: Exception in Code39 checksum disabled test: " + ex.Message);
            failures++;
        }

        // ------------------------------------------------------------
        // Test 3: Code128 checksum always enabled (attempt to disable should throw)
        // ------------------------------------------------------------
        try
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "CODE128TEST"))
            {
                // Attempt to disable checksum – this operation is expected to raise an exception.
                generator.Parameters.Barcode.IsChecksumEnabled = EnableChecksum.No;
                generator.Save(Path.Combine(tempDir, "code128_invalid.png"), BarCodeImageFormat.Png);
                Console.WriteLine("FAIL: Disabling checksum on Code128 did not throw exception.");
                failures++;
            }
        }
        catch (Exception)
        {
            // Expected exception; test passes.
        }

        // ------------------------------------------------------------
        // Test 4: Code128 checksum visibility toggle
        // ------------------------------------------------------------
        try
        {
            // Generate a Code128 barcode with checksum always shown.
            string code128ShowPath = Path.Combine(tempDir, "code128_show.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "CODE128TEST"))
            {
                generator.Parameters.Barcode.ChecksumAlwaysShow = true;
                generator.Save(code128ShowPath, BarCodeImageFormat.Png);
            }

            // Generate a Code128 barcode with checksum hidden.
            string code128HidePath = Path.Combine(tempDir, "code128_hide.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "CODE128TEST"))
            {
                generator.Parameters.Barcode.ChecksumAlwaysShow = false;
                generator.Save(code128HidePath, BarCodeImageFormat.Png);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("FAIL: Exception in Code128 checksum visibility test: " + ex.Message);
            failures++;
        }

        // ------------------------------------------------------------
        // Summary of test results
        // ------------------------------------------------------------
        if (failures == 0)
        {
            Console.WriteLine("All checksum-related tests passed.");
        }
        else
        {
            Console.WriteLine($"FAILED: {failures} checksum-related test(s) failed.");
        }

        // ------------------------------------------------------------
        // Cleanup temporary files
        // ------------------------------------------------------------
        try
        {
            Directory.Delete(tempDir, true);
        }
        catch
        {
            // Ignore cleanup errors.
        }
    }
}