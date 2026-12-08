// Title: BarCodeReader StripFNC Demonstration
// Description: This example generates a Code128 barcode containing FNC symbols and verifies that BarCodeReader can strip or retain those symbols based on the StripFNC setting.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition APIs, focusing on the BarcodeGenerator and BarCodeReader classes. Typical scenarios include creating barcodes with special function characters and controlling their presence during decoding. Developers often need to toggle StripFNC to meet data processing requirements, making this pattern common in unit tests and integration checks.
// Prompt: Write a unit test verifying BarCodeReader removes FNC symbols when StripFNC is false.
// Tags: barcode, code128, fnc, stripfnc, generation, recognition, unit-test, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode with FNC symbols and
/// validates the behavior of <see cref="BarCodeReader"/> when the
/// <c>StripFNC</c> setting is toggled.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the console application.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary working directory and output file path.
        // --------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string imagePath = Path.Combine(tempDir, "Code128FNC.png");

        // --------------------------------------------------------------------
        // Define FNC characters (Unicode 0xF1, 0xF2, 0xF3) and embed them
        // into the barcode text.
        // --------------------------------------------------------------------
        string fnc1 = ((char)0xF1).ToString();
        string fnc2 = ((char)0xF2).ToString();
        string fnc3 = ((char)0xF3).ToString();
        string codeText = "Aspose" + fnc1 + fnc2 + fnc3;

        // --------------------------------------------------------------------
        // Generate a Code128 barcode image that includes the FNC symbols.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created successfully.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("FAILED: Barcode image was not created.");
            return;
        }

        bool testFailed = false;

        // --------------------------------------------------------------------
        // Test 1: Read with StripFNC = false (FNC symbols should be removed).
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            reader.BarcodeSettings.StripFNC = false;
            var results = reader.ReadBarCodes();

            if (results.Length == 0)
            {
                Console.WriteLine("FAILED: No barcode detected with StripFNC = false.");
                testFailed = true;
            }
            else
            {
                string resultText = results[0].CodeText ?? string.Empty;
                if (resultText.Contains("<FNC"))
                {
                    Console.WriteLine("FAILED: FNC symbols were not stripped when StripFNC = false.");
                    testFailed = true;
                }
                else
                {
                    Console.WriteLine("StripFNC = false: Passed (FNC symbols removed).");
                }
            }
        }

        // --------------------------------------------------------------------
        // Test 2: Read with StripFNC = true (FNC symbols should be present).
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            reader.BarcodeSettings.StripFNC = true;
            var results = reader.ReadBarCodes();

            if (results.Length == 0)
            {
                Console.WriteLine("FAILED: No barcode detected with StripFNC = true.");
                testFailed = true;
            }
            else
            {
                string resultText = results[0].CodeText ?? string.Empty;
                if (!resultText.Contains("<FNC"))
                {
                    Console.WriteLine("FAILED: FNC symbols were not present when StripFNC = true.");
                    testFailed = true;
                }
                else
                {
                    Console.WriteLine("StripFNC = true: Passed (FNC symbols present).");
                }
            }
        }

        // --------------------------------------------------------------------
        // Report overall test outcome.
        // --------------------------------------------------------------------
        if (testFailed)
        {
            Console.WriteLine("FAILED: One or more checks failed.");
        }
        else
        {
            Console.WriteLine("All checks passed.");
        }

        // --------------------------------------------------------------------
        // Clean up temporary files and directories.
        // --------------------------------------------------------------------
        try
        {
            if (File.Exists(imagePath))
                File.Delete(imagePath);
            Directory.Delete(tempDir, true);
        }
        catch
        {
            // Ignoring cleanup errors to avoid masking test results.
        }
    }
}