// Title: Validate AllowIncorrectBarcodes does not affect decoded CodeText
// Description: Demonstrates generating a Code128 barcode, decoding it with and without the AllowIncorrectBarcodes setting, and confirming the decoded text remains identical.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader with QualitySettings to control decoding tolerance. Developers often need to verify that enabling tolerance options like AllowIncorrectBarcodes does not modify results for valid barcodes, a common validation step in automated testing pipelines.
// Prompt: Validate that enabling AllowIncorrectBarcodes does not alter the decoded CodeText of valid barcodes.
// Tags: code128, allowincorrectbarcodes, barcode generation, barcode recognition, qualitysettings, validation

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode, reads it with different
/// AllowIncorrectBarcodes settings, and verifies the decoded text is unchanged.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, two reads, and validation.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "AllowIncorrectTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the text to encode and the output image path
        string barcodeText = "Test12345";
        string imagePath = Path.Combine(tempFolder, "code128.png");

        // Generate a valid Code128 barcode and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, barcodeText))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Ensure the image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // -----------------------------------------------------------------
        // Decode without allowing incorrect barcodes (strict mode)
        // -----------------------------------------------------------------
        string codeTextWithout = null;
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            reader.QualitySettings.AllowIncorrectBarcodes = false;
            BarCodeResult[] results = reader.ReadBarCodes();
            if (results.Length > 0)
                codeTextWithout = results[0].CodeText;
        }

        // -----------------------------------------------------------------
        // Decode with AllowIncorrectBarcodes enabled (tolerant mode)
        // -----------------------------------------------------------------
        string codeTextWith = null;
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            reader.QualitySettings.AllowIncorrectBarcodes = true;
            BarCodeResult[] results = reader.ReadBarCodes();
            if (results.Length > 0)
                codeTextWith = results[0].CodeText;
        }

        // Validate that the decoded text is identical in both modes
        bool unchanged = !string.IsNullOrEmpty(codeTextWithout) &&
                         !string.IsNullOrEmpty(codeTextWith) &&
                         codeTextWithout == codeTextWith;

        // Output the results
        Console.WriteLine($"Decoded without AllowIncorrectBarcodes: {codeTextWithout}");
        Console.WriteLine($"Decoded with AllowIncorrectBarcodes:    {codeTextWith}");
        Console.WriteLine($"CodeText unchanged: {unchanged}");

        // Cleanup temporary files and folder
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore any errors during cleanup
        }
    }
}