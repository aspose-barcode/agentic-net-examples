// Title: Integration test for QR barcode generation and verification using Aspose.BarCode
// Description: Demonstrates generating a QR barcode, saving it to a temporary file, and verifying that the encoded data can be decoded back to the original string.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them, a common workflow for developers implementing end‑to‑end barcode validation in automated tests or CI pipelines.
// Prompt: Write integration test verifying barcode image can be decoded back to original data using third‑party scanner library.
// Tags: qr, barcode, generation, recognition, integration-test, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Provides an integration test that generates a QR barcode, saves it, decodes it, and validates the result.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the test. Generates a QR barcode, decodes it, and reports success or failure.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for test artifacts
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the output path and the original data to encode
        string barcodePath = Path.Combine(tempFolder, "test.png");
        string originalText = "TestData123";

        // Generate a QR barcode image using Aspose.BarCode
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, originalText))
        {
            // Set the module size (pixel dimension) for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            // Save the generated barcode as a PNG file
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image file was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            Cleanup(tempFolder);
            return;
        }

        // Decode the barcode image and compare the result with the original text
        bool decodeSuccess = false;
        using (var reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
            if (results.Length > 0 && results[0].CodeText == originalText)
            {
                decodeSuccess = true;
            }
        }

        // Output the test result to the console
        Console.WriteLine(decodeSuccess
            ? "Integration test passed: decoded text matches original."
            : "Integration test failed: decoded text does not match original.");

        // Clean up temporary files and directories
        Cleanup(tempFolder);
    }

    /// <summary>
    /// Deletes the specified folder and its contents, handling any exceptions that may occur.
    /// </summary>
    /// <param name="folderPath">The path of the folder to delete.</param>
    static void Cleanup(string folderPath)
    {
        try
        {
            if (Directory.Exists(folderPath))
            {
                Directory.Delete(folderPath, true);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Cleanup error: {ex.Message}");
        }
    }
}