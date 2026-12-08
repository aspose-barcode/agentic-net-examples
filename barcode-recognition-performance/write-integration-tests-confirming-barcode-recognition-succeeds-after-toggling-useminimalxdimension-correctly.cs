// Title: Integration test for barcode recognition with XDimension settings
// Description: Demonstrates generating Code128 barcodes, then reading them using Aspose.BarCode with normal and minimal XDimension modes to verify recognition.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding them, and QualitySettings for configuring XDimension behavior. Typical scenarios include automated testing of barcode readability under different rendering options, a common need for developers integrating barcode scanning into CI pipelines.
// Prompt: Write integration tests confirming barcode recognition succeeds after toggling UseMinimalXDimension correctly.
// Tags: barcode, code128, xdimension, minimalxdimension, integration-test, generation, recognition, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing.Imaging;

/// <summary>
/// Contains the entry point for the barcode integration test example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates test barcodes, reads them with different XDimension settings, and reports results.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for test images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Prepare test data: a list of file paths paired with the expected barcode text
        var testBarcodes = new List<(string FilePath, string CodeText)>();
        for (int i = 1; i <= 5; i++)
        {
            string codeText = $"TestCode{i:D2}";
            string filePath = Path.Combine(tempFolder, $"code{i}.png");
            testBarcodes.Add((filePath, codeText));

            // Generate a Code128 barcode image and save it as PNG
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
        }

        int totalTests = 0;
        int passedTests = 0;

        // Iterate over each generated barcode and run two recognition tests per image
        foreach (var (filePath, expectedText) in testBarcodes)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                continue;
            }

            // Test with normal XDimension (default behavior)
            totalTests++;
            bool normalResult = ReadAndValidate(filePath, expectedText, XDimensionMode.Normal, 0f);
            if (normalResult) passedTests++;

            // Test with UseMinimalXDimension enabled and a minimal X dimension value
            totalTests++;
            bool minimalResult = ReadAndValidate(filePath, expectedText, XDimensionMode.UseMinimalXDimension, 1f);
            if (minimalResult) passedTests++;
        }

        Console.WriteLine($"Integration test completed. Passed {passedTests} of {totalTests} checks.");

        // Clean up temporary files and folder; ignore any errors during deletion
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Suppress cleanup exceptions
        }
    }

    /// <summary>
    /// Reads a barcode image using the specified XDimension mode and validates the decoded text.
    /// </summary>
    /// <param name="imagePath">Path to the barcode image file.</param>
    /// <param name="expectedText">The barcode text that is expected to be decoded.</param>
    /// <param name="mode">The XDimension mode to apply (Normal or UseMinimalXDimension).</param>
    /// <param name="minimalXDim">The minimal X dimension value used when <paramref name="mode"/> is <c>UseMinimalXDimension</c>.</param>
    /// <returns><c>true</c> if the expected text is successfully decoded; otherwise, <c>false</c>.</returns>
    static bool ReadAndValidate(string imagePath, string expectedText, XDimensionMode mode, float minimalXDim)
    {
        try
        {
            // Initialize the barcode reader for Code128 symbology
            using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
            {
                // Apply the requested XDimension configuration
                reader.QualitySettings.XDimension = mode;
                if (mode == XDimensionMode.UseMinimalXDimension)
                {
                    reader.QualitySettings.MinimalXDimension = minimalXDim;
                }

                // Perform the recognition
                BarCodeResult[] results = reader.ReadBarCodes();
                if (results.Length == 0)
                {
                    Console.WriteLine($"[FAIL] No barcodes detected in '{Path.GetFileName(imagePath)}' with mode {mode}.");
                    return false;
                }

                // Verify that at least one result matches the expected text
                foreach (var result in results)
                {
                    if (result.CodeText == expectedText)
                    {
                        Console.WriteLine($"[PASS] Detected '{result.CodeText}' in '{Path.GetFileName(imagePath)}' with mode {mode}.");
                        return true;
                    }
                }

                Console.WriteLine($"[FAIL] Expected '{expectedText}' but got different text in '{Path.GetFileName(imagePath)}' with mode {mode}.");
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[ERROR] Exception while reading '{Path.GetFileName(imagePath)}' with mode {mode}: {ex.Message}");
            return false;
        }
    }
}