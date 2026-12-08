// Title: Diagnostic Mode Logging of Barcode Element Sizes with UseMinimalXDimension
// Description: Demonstrates how to generate a Code128 barcode, enable the UseMinimalXDimension quality setting, and log diagnostic information about the barcode detection process.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the BarcodeGenerator for creating barcodes and the BarCodeReader with QualitySettings for advanced decoding options. Developers commonly use these APIs to produce barcodes, fine‑tune scanning parameters, and obtain detailed diagnostics such as element dimensions, especially when minimal X dimension detection is required.
// Prompt: Create a diagnostic mode that logs each barcode element size when UseMinimalXDimension is active.
// Tags: code128, barcode, diagnostics, minimalxdimension, generation, recognition, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode, enables minimal X‑dimension detection,
/// and logs diagnostic information about the decoding process.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it with minimal X‑dimension mode,
    /// and outputs diagnostic details to the console.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary folder and file path for the barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "DiagBarcode_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "barcode.png");

        // Generate a simple Code128 barcode and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // No explicit size settings; default AutoSizeMode.None will compute size from XDimension
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Set up the barcode reader for Code128 with minimal X‑dimension detection enabled
        BaseDecodeType decodeType = DecodeType.Code128;
        using (var reader = new BarCodeReader(barcodePath, decodeType))
        {
            // Enable minimal X dimension detection and define the minimal element size in pixels
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 2f; // minimal element size in pixels

            // Perform barcode detection
            BarCodeResult[] results = reader.ReadBarCodes();

            // Log diagnostic information about the quality settings and detection results
            Console.WriteLine($"UseMinimalXDimension enabled: {reader.QualitySettings.XDimension == XDimensionMode.UseMinimalXDimension}");
            Console.WriteLine($"MinimalXDimension set to: {reader.QualitySettings.MinimalXDimension} pixels");
            Console.WriteLine($"Number of barcodes detected: {results.Length}");

            // Iterate through each detected barcode and output its details
            for (int i = 0; i < results.Length; i++)
            {
                BarCodeResult result = results[i];
                Console.WriteLine($"Barcode {i + 1}:");
                Console.WriteLine($"  CodeText: {result.CodeText}");
                Console.WriteLine($"  CodeType: {result.CodeTypeName}");
                Console.WriteLine($"  ReadingQuality: {result.ReadingQuality}");
            }
        }

        // Clean up temporary files (optional)
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}