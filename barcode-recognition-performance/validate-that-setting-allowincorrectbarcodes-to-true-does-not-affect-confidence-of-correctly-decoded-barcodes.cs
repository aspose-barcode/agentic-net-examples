// Title: Validate AllowIncorrectBarcodes does not change confidence for correct barcodes
// Description: Demonstrates generating a Code128 barcode, reading it with AllowIncorrectBarcodes set to true and false, and confirming that the confidence score remains unchanged.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to configure QualitySettings (AllowIncorrectBarcodes) during barcode reading. It shows typical usage of BarcodeGenerator, BarCodeReader, and BarCodeResult classes for developers needing to validate recognition confidence while handling potentially incorrect barcodes.
// Prompt: Validate that setting AllowIncorrectBarcodes to true does not affect confidence of correctly decoded barcodes.
// Tags: code128, barcode generation, barcode recognition, allowincorrectbarcodes, confidence, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates that toggling AllowIncorrectBarcodes does not affect the confidence of correctly decoded barcodes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a barcode, reads it with different AllowIncorrectBarcodes settings, and validates confidence values.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the test files
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "code128.png");

        try
        {
            // -------------------------------------------------
            // Generate a correct Code128 barcode and save as PNG
            // -------------------------------------------------
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Aspose123"))
            {
                generator.Save(barcodePath, BarCodeImageFormat.Png);
            }

            // -------------------------------------------------
            // Read the barcode with AllowIncorrectBarcodes = false
            // -------------------------------------------------
            BarCodeConfidence confidenceFalse;
            using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
            {
                reader.QualitySettings.AllowIncorrectBarcodes = false;
                BarCodeResult[] results = reader.ReadBarCodes();

                if (results.Length == 0)
                {
                    Console.WriteLine("No barcode detected with AllowIncorrectBarcodes = false.");
                    return;
                }

                confidenceFalse = results[0].Confidence;
                Console.WriteLine($"Confidence (AllowIncorrectBarcodes = false): {confidenceFalse}");
            }

            // -------------------------------------------------
            // Read the same barcode with AllowIncorrectBarcodes = true
            // -------------------------------------------------
            BarCodeConfidence confidenceTrue;
            using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
            {
                reader.QualitySettings.AllowIncorrectBarcodes = true;
                BarCodeResult[] results = reader.ReadBarCodes();

                if (results.Length == 0)
                {
                    Console.WriteLine("No barcode detected with AllowIncorrectBarcodes = true.");
                    return;
                }

                confidenceTrue = results[0].Confidence;
                Console.WriteLine($"Confidence (AllowIncorrectBarcodes = true): {confidenceTrue}");
            }

            // -------------------------------------------------
            // Validate that the confidence values are identical
            // -------------------------------------------------
            if (confidenceFalse == confidenceTrue)
            {
                Console.WriteLine("Validation passed: AllowIncorrectBarcodes does not affect confidence of correctly decoded barcodes.");
            }
            else
            {
                Console.WriteLine("Validation failed: Confidence differs when AllowIncorrectBarcodes is toggled.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            // Clean up temporary files and directory
            try
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
            catch
            {
                // Suppress any cleanup errors
            }
        }
    }
}