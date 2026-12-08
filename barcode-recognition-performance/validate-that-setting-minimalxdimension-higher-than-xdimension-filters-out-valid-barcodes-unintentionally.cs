// Title: Minimal XDimension Filtering Demo
// Description: Demonstrates how setting MinimalXDimension higher than the barcode's XDimension can unintentionally filter out valid barcodes.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create a barcode, and BarCodeReader with QualitySettings to control XDimension handling. Developers often need to adjust MinimalXDimension to improve detection accuracy for low‑resolution images, but setting it too high may exclude valid barcodes. The example illustrates typical API classes (BarcodeGenerator, BarCodeReader, QualitySettings) and common scenarios in barcode processing pipelines.
/// Prompt: Validate that setting MinimalXDimension higher than XDimension filters out valid barcodes unintentionally.
// Tags: barcode symbology, generation, recognition, xdimension, minimalxdimension, code128, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates the effect of MinimalXDimension settings on barcode recognition.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// Generates a Code128 barcode, then attempts to read it with different MinimalXDimension values.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the generated barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "XDimTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Full path to the barcode image file
        string barcodePath = Path.Combine(tempFolder, "barcode.png");

        // Generate a Code128 barcode with a specific XDimension (2 points)
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "AsposeTest"))
        {
            generator.Parameters.Barcode.XDimension.Point = 2f;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to generate barcode image.");
            return;
        }

        // Local function to read the barcode using a specified MinimalXDimension
        int ReadBarcode(float minimalXDimension)
        {
            using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
            {
                // Enable the UseMinimalXDimension mode and set the desired minimal value
                reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
                reader.QualitySettings.MinimalXDimension = minimalXDimension;

                try
                {
                    var results = reader.ReadBarCodes();
                    return results?.Length ?? 0;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Reading failed: {ex.Message}");
                    return 0;
                }
            }
        }

        // Attempt to read with MinimalXDimension lower than the generator's XDimension (expected to succeed)
        int countLow = ReadBarcode(1f);
        Console.WriteLine($"Barcodes read with MinimalXDimension=1 (lower): {countLow}");

        // Attempt to read with MinimalXDimension higher than the generator's XDimension (may filter out the barcode)
        int countHigh = ReadBarcode(5f);
        Console.WriteLine($"Barcodes read with MinimalXDimension=5 (higher): {countHigh}");

        // Cleanup temporary files and folder
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}