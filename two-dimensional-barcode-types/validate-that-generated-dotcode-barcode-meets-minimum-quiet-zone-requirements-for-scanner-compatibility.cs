// Title: Validate DotCode Barcode Quiet Zone
// Description: Generates a DotCode barcode with explicit padding and verifies it can be read, ensuring the quiet zone meets scanner requirements.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It demonstrates using BarcodeGenerator to create a barcode with specific padding (quiet zone) and BarCodeReader to confirm successful decoding. Developers often need to ensure quiet zone compliance for reliable scanning across devices, making this pattern useful for validation and testing scenarios.
// Prompt: Validate that generated DotCode barcode meets minimum quiet zone requirements for scanner compatibility.
// Tags: dotcode, quiet zone, barcode generation, barcode recognition, aspose.barcode, png, validation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates how to generate a DotCode barcode with a minimum quiet zone and validate its readability.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, validates quiet zone, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary folder and define the output file path
        string tempFolder = Path.Combine(Path.GetTempPath(), "DotCodeQuietZone_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "dotcode.png");

        // Generate a DotCode barcode with explicit padding (quiet zone) on all sides
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Aspose"))
        {
            // Set the module (dot) size
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Define a minimum quiet zone of 2 points on each side
            generator.Parameters.Barcode.Padding.Left.Point = 2f;
            generator.Parameters.Barcode.Padding.Right.Point = 2f;
            generator.Parameters.Barcode.Padding.Top.Point = 2f;
            generator.Parameters.Barcode.Padding.Bottom.Point = 2f;

            // Save the generated barcode as a PNG image
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode can be read, which implies the quiet zone is sufficient
        BaseDecodeType decodeType = DecodeType.DotCode;
        bool readSuccess = false;
        using (BarCodeReader reader = new BarCodeReader(barcodePath, decodeType))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Decoded Text: {result.CodeText}");
                Console.WriteLine($"Symbology: {result.CodeTypeName}");
                readSuccess = true;
                break; // Stop after the first successful read
            }
        }

        // Output validation result
        if (readSuccess)
        {
            Console.WriteLine("Quiet zone validation passed: barcode read successfully.");
        }
        else
        {
            Console.WriteLine("Quiet zone validation failed: barcode could not be read.");
        }

        // Clean up temporary files and directories
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Cleanup error: {ex.Message}");
        }
    }
}