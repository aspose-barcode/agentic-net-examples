// Title: Generate Low‑Resolution Barcode and Verify Readability
// Description: Demonstrates setting the BarcodeGenerator resolution to 72 dpi, creating a Code128 barcode image, and confirming it can be decoded.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to produce barcodes with custom resolution settings and BarCodeReader to validate the output. Developers working with low‑resolution displays, printing, or embedded devices often need to ensure barcodes remain readable at reduced DPI. Key API classes include BarcodeGenerator, BarCodeReader, and related parameter objects.
// Prompt: Set BarcodeGenerator resolution to 72 dpi, test barcode generation meets low‑resolution display requirements.
// Tags: barcode, code128, generation, recognition, low resolution, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a low‑resolution Code128 barcode,
/// saves it as a PNG image, and verifies that it can be read back.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode at 72 dpi,
    /// reads it to confirm readability, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "LowResBarcode_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the full path for the generated PNG file
        string barcodePath = Path.Combine(tempFolder, "barcode.png");

        // Generate a Code128 barcode with a resolution of 72 dpi
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Parameters.Resolution = 72f; // Set low resolution
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image exists and can be decoded
        if (File.Exists(barcodePath))
        {
            BaseDecodeType decodeType = DecodeType.Code128;

            // Use BarCodeReader to read the generated barcode
            using (BarCodeReader reader = new BarCodeReader(barcodePath, decodeType))
            {
                var results = reader.ReadBarCodes();

                // Output details of each decoded barcode
                foreach (var result in results)
                {
                    Console.WriteLine($"Read CodeText: {result.CodeText}");
                    Console.WriteLine($"Code Type: {result.CodeTypeName}");
                    Console.WriteLine($"Reading Quality: {result.ReadingQuality}");
                }

                // Inform if no barcode was detected
                if (results.Length == 0)
                {
                    Console.WriteLine("No barcode detected at 72 dpi resolution.");
                }
            }
        }
        else
        {
            Console.WriteLine("Failed to generate barcode image.");
        }

        // Clean up temporary files and folder
        try
        {
            if (File.Exists(barcodePath))
            {
                File.Delete(barcodePath);
            }
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore any errors during cleanup
        }
    }
}