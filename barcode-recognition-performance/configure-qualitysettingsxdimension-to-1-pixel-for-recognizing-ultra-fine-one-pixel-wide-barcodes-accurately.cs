// Title: Ultra‑fine One‑Pixel Barcode Generation and Recognition
// Description: Demonstrates how to generate a Code128 barcode with a 1‑pixel XDimension and configure the reader to recognize ultra‑fine barcodes accurately.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes with specific XDimension settings and BarCodeReader with QualitySettings to fine‑tune detection of minimal‑width barcodes. Developers working with high‑density or low‑resolution barcodes often need to adjust XDimension and minimal XDimension parameters to ensure reliable scanning.
// Prompt: Configure QualitySettings.XDimension to 1 pixel for recognizing ultra‑fine one‑pixel wide barcodes accurately.
// Tags: code128, barcode generation, barcode recognition, xdimension, qualitysettings, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a 1‑pixel wide Code128 barcode and recognizing it using ultra‑fine XDimension settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the sample. Generates a barcode, reads it, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a temporary directory for the sample files
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define the full path for the generated barcode image
        string imagePath = Path.Combine(tempDir, "barcode.png");

        // Generate a Code128 barcode with XDimension set to 1 pixel
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Test123"))
        {
            // Set the XDimension (module width) to 1 point (approximately 1 pixel)
            generator.Parameters.Barcode.XDimension.Point = 1f;
            // Save the barcode as a PNG image
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Read the barcode using ultra‑fine XDimension settings
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            // Instruct the reader to use minimal XDimension mode
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            // Specify the minimal XDimension value (1 pixel) for detection
            reader.QualitySettings.MinimalXDimension = 1f;

            // Perform barcode detection
            BarCodeResult[] results = reader.ReadBarCodes();
            foreach (var result in results)
            {
                // Output the detected barcode text to the console
                Console.WriteLine($"Detected code text: {result.CodeText}");
            }
        }

        // Clean up temporary files and directory
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempDir);
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}