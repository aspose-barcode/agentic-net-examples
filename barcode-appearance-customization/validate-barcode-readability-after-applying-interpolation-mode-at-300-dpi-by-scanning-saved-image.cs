// Title: Validate barcode readability with interpolation at 300 dpi
// Description: Demonstrates generating a DataMatrix barcode using Aspose.BarCode with interpolation mode at 300 dpi, saving it as PNG, and then scanning the image to confirm readability.
// Category-Description: This example belongs to the Aspose.BarCode image generation and recognition category. It showcases the use of BarcodeGenerator for creating high‑resolution barcodes with AutoSizeMode.Interpolation, and BarCodeReader for decoding. Developers often need to verify that barcodes remain scannable after applying image processing settings such as DPI and interpolation, making this pattern useful for quality‑control pipelines.
// Prompt: Validate barcode readability after applying Interpolation mode at 300 dpi by scanning the saved image.
// Tags: datamatrix, interpolation, 300dpi, barcode generation, barcode recognition, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that creates a DataMatrix barcode with interpolation at 300 dpi,
/// saves it to a temporary PNG file, and then verifies its readability using a barcode reader.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, validates it, and cleans up the temporary file.
    /// </summary>
    static void Main()
    {
        // Define a temporary file path for the generated barcode image.
        string tempPath = Path.Combine(Path.GetTempPath(), "barcode_interpolation.png");

        // Generate a DataMatrix barcode using interpolation mode and a resolution of 300 dpi.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ASPOSE"))
        {
            // Set the auto‑size mode to interpolation for smoother scaling.
            generator.Parameters.AutoSizeMode = AutoSizeMode.Interpolation;

            // Define image dimensions in pixels.
            generator.Parameters.ImageWidth.Pixels = 300f;
            generator.Parameters.ImageHeight.Pixels = 300f;

            // Set the X‑dimension (module size) of the barcode.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Apply a resolution of 300 dpi.
            generator.Parameters.Resolution = 300f;

            // Save the generated barcode as a PNG file.
            generator.Save(tempPath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image file was successfully created.
        if (!File.Exists(tempPath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the saved image and attempt to decode any barcodes it contains.
        using (BarCodeReader reader = new BarCodeReader(tempPath, DecodeType.AllSupportedTypes))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            // If any barcodes were detected, output their details.
            if (results.Length > 0)
            {
                foreach (BarCodeResult result in results)
                {
                    Console.WriteLine($"CodeType: {result.CodeTypeName}");
                    Console.WriteLine($"CodeText: {result.CodeText}");
                    Console.WriteLine($"ReadingQuality: {result.ReadingQuality}");
                }
                Console.WriteLine("Barcode is readable.");
            }
            else
            {
                Console.WriteLine("No barcode detected. Barcode is not readable.");
            }
        }

        // Attempt to delete the temporary file; ignore any errors that occur during cleanup.
        try
        {
            File.Delete(tempPath);
        }
        catch
        {
            // Cleanup errors are non‑critical; they are intentionally ignored.
        }
    }
}