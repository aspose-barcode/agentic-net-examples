// Title: Verify MinimalXDimension default when UseMinimalXDimension is disabled
// Description: Demonstrates how to generate a barcode, read it, and confirm that the MinimalXDimension property remains zero when the UseMinimalXDimension option is not enabled.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows usage of BarcodeGenerator, BarCodeReader, and QualitySettings to validate default settings. Developers often need to ensure default quality parameters such as MinimalXDimension are correctly applied before customizing them, especially in automated testing scenarios.
// Prompt: Create unit tests ensuring MinimalXDimension defaults to zero when UseMinimalXDimension is false.
// Tags: barcode, minimalxdimension, usedefault, generation, recognition, aspose.barcode, unit-test

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode, reads it, and verifies that
/// the MinimalXDimension property defaults to zero when the UseMinimalXDimension
/// setting is not enabled.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, reading, validation,
    /// and cleanup of temporary files.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for test files
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the full path for the barcode image
        string barcodePath = Path.Combine(tempFolder, "test.png");

        // Generate a simple Code128 barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Test123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Read the generated barcode and verify MinimalXDimension default value
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            // No changes to QualitySettings; XDimension mode remains default (Normal)
            double minimalX = reader.QualitySettings.MinimalXDimension;

            Console.WriteLine($"MinimalXDimension default value: {minimalX}");

            // Validate that the default is effectively zero
            if (Math.Abs(minimalX) > 0.0001)
            {
                Console.WriteLine("Test Failed: MinimalXDimension is not zero when UseMinimalXDimension is false.");
            }
            else
            {
                Console.WriteLine("Test Passed: MinimalXDimension defaults to zero when UseMinimalXDimension is false.");
            }
        }

        // Clean up temporary files and directory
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
}