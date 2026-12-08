// Title: Validate AllowIncorrectBarcodes returns null Confidence
// Description: Demonstrates how to generate a Code128 barcode, read it with AllowIncorrectBarcodes enabled, and verify that the Confidence property of BarCodeResult is null.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, showcasing the use of BarcodeGenerator, BarCodeReader, and QualitySettings to handle potentially incorrect barcodes. Developers often need to adjust quality settings for tolerant reading and check result metadata such as Confidence when building robust scanning solutions.
// Prompt: Write unit tests verifying that AllowIncorrectBarcodes returns BarCodeResult.Confidence as null.
// Tags: barcode generation, barcode recognition, allowincorrectbarcodes, confidence, code128, aspose.barcode, unit testing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a barcode, reading it with tolerant settings, and verifying that the Confidence value is null.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a temporary barcode image, runs the verification test, outputs the result, and cleans up.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the full path for the barcode image
        string barcodePath = Path.Combine(tempFolder, "code128.png");

        // Generate a simple Code128 barcode and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Execute the test that verifies Confidence is null when AllowIncorrectBarcodes is true
        bool testResult = TestAllowIncorrectBarcodes(barcodePath);
        Console.WriteLine("Test AllowIncorrectBarcodes => Confidence null: " + (testResult ? "PASSED" : "FAILED"));

        // Clean up temporary files and folder
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup failure should not affect test result
        }
    }

    /// <summary>
    /// Reads the specified barcode image with AllowIncorrectBarcodes enabled and checks that each result's Confidence is null.
    /// </summary>
    /// <param name="imagePath">Full path to the barcode image file.</param>
    /// <returns>True if all read results have null Confidence; otherwise false.</returns>
    static bool TestAllowIncorrectBarcodes(string imagePath)
    {
        // Verify that the image file exists before attempting to read
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Barcode image not found.");
            return false;
        }

        // Initialize the barcode reader for Code128 symbology
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            // Enable reading of potentially incorrect barcodes
            reader.QualitySettings.AllowIncorrectBarcodes = true;

            // Perform the read operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Ensure that at least one barcode was detected
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcodes were read.");
                return false;
            }

            // Verify that the Confidence property is null for each result
            foreach (BarCodeResult result in results)
            {
                if (result.Confidence != null)
                {
                    Console.WriteLine($"Barcode '{result.CodeText}' has non-null Confidence: {result.Confidence}");
                    return false;
                }
            }
        }

        // All checks passed
        return true;
    }
}