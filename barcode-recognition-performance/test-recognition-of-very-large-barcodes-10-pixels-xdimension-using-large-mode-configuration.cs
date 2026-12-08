// Title: Large XDimension Barcode Generation and Recognition Example
// Description: Demonstrates generating a Code128 barcode with an XDimension greater than 10 pixels and recognizing it using the Large XDimension mode.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating high‑resolution barcodes and BarCodeReader with QualitySettings.XDimension set to Large for accurate decoding. Developers working with oversized barcodes, custom printing requirements, or high‑density scanning scenarios commonly use these APIs.
// Prompt: Test recognition of very large barcodes (>10 pixels XDimension) using Large mode configuration.
// Tags: barcode, code128, large mode, xdimension, generation, recognition, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates creating a barcode with a large XDimension and reading it using the Large mode configuration.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, saves it to a temporary file, reads it back,
    /// and outputs the recognition results to the console.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a unique temporary folder and file path for the barcode image
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "LargeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "large_barcode.png");

        // --------------------------------------------------------------
        // Generate a Code128 barcode with an XDimension larger than 10px
        // --------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "LargeXDimTest"))
        {
            // Set the module width to 12 pixels (point unit)
            generator.Parameters.Barcode.XDimension.Point = 12f;
            // Save the barcode as a PNG image
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // -------------------------------------------------
        // Verify that the barcode image was successfully saved
        // -------------------------------------------------
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------
        // Recognize the barcode using the Large XDimension mode setting
        // --------------------------------------------------------------
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            // Enable Large mode to correctly handle the oversized XDimension
            reader.QualitySettings.XDimension = XDimensionMode.Large;
            BarCodeResult[] results = reader.ReadBarCodes();

            Console.WriteLine($"Barcodes read (Large mode): {results.Length}");
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"Type: {result.CodeTypeName}, Text: {result.CodeText}, Quality: {result.ReadingQuality}");
            }
        }

        // ------------------------------
        // Clean up temporary files/folders
        // ------------------------------
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Suppress any cleanup exceptions
        }
    }
}