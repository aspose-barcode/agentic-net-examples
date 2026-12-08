// Title: Detect Large Barcodes in High‑Resolution Scans Using XDimension Settings
// Description: Demonstrates how to configure QualitySettings.XDimension to 6 pixels for reliable detection of large barcodes in high‑resolution images.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with customized QualitySettings. It shows how to adjust minimal X‑dimension to improve detection of large symbologies in high‑DPI scans. Developers working with barcode scanning, image preprocessing, or quality tuning will find this pattern useful.
// Prompt: Set QualitySettings.XDimension to 6 pixels for detecting large barcodes in high‑resolution scans.
// Tags: barcode, recognition, xdimension, high-resolution, code128, aspose.barcode, qualitysettings, image-processing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a high‑resolution Code128 barcode,
/// then reads it using customized QualitySettings to detect large barcodes
/// (minimum X‑dimension set to 6 pixels).
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, reads it with
    /// specific X‑dimension settings, outputs the results, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the full path for the generated barcode image
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // ------------------------------------------------------------
        // Generate a high‑resolution barcode image (300 DPI)
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Parameters.Resolution = 300; // Set DPI to high resolution
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Read the barcode with QualitySettings configured for large barcodes
        // ------------------------------------------------------------
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            // Use minimal X‑dimension mode and set the minimal element size to 6 pixels
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 6f; // 6 pixels

            // Perform the recognition
            BarCodeResult[] results = reader.ReadBarCodes();
            Console.WriteLine($"Barcodes read: {results.Length}");

            // Output each detected barcode's type and text
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // ------------------------------------------------------------
        // Clean up temporary files and folder
        // ------------------------------------------------------------
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);

            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored – cleanup failures should not affect program exit
        }
    }
}