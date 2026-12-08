// Title: Ignore whitespace when decoding Code39 barcodes with BarCodeReader
// Description: Demonstrates configuring BarCodeReader to strip whitespace (FNC characters) while decoding a Code39 barcode that contains spaces.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It shows how to use BarcodeGenerator to create a barcode, then BarCodeReader with its BarcodeSettings.StripFNC property to ignore whitespace during decoding. Developers working with barcode scanning, especially Code39, often need to handle embedded spaces or control characters; this pattern illustrates the typical API usage (BarcodeGenerator, BarCodeReader, EncodeTypes, DecodeType) for such scenarios.
// Prompt: Set BarCodeReader to ignore white space when decoding Code39 barcodes in scanned images.
// Tags: code39, barcode, whitespace, stripfnc, generation, recognition, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code39 barcode containing spaces and
/// reads it while ignoring whitespace using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, decodes it while stripping
    /// whitespace, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare temporary file paths
        // --------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "code39.png");

        // --------------------------------------------------------------------
        // Generate a Code39 barcode that includes spaces in the encoded text
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "A B C"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2f;   // narrow bar width
            generator.Parameters.Barcode.BarHeight.Pixels = 50f; // bar height
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Verify that the barcode image was successfully created
        // --------------------------------------------------------------------
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Read the barcode while ignoring whitespace (StripFNC)
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code39))
        {
            // Instruct the reader to strip FNC characters (including spaces) before decoding
            reader.BarcodeSettings.StripFNC = true;

            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Detected Code Type: {result.CodeTypeName}");
                Console.WriteLine($"Decoded Text: {result.CodeText}");
            }
        }

        // --------------------------------------------------------------------
        // Clean up temporary files
        // --------------------------------------------------------------------
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempDir);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program exit
        }
    }
}