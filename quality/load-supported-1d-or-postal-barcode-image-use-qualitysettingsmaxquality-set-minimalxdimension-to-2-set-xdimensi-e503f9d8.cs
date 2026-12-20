// Title: Read a Code128 barcode with maximum quality settings and export results as CSV
// Description: Demonstrates loading a generated Code128 barcode image, applying Aspose.BarCode's MaxQuality settings, configuring minimal X dimension, and printing reading quality information in CSV format.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to configure QualitySettings (including XDimensionMode and MinimalXDimension) for high‑accuracy reads. It uses BarCodeReader, QualitySettings, and XDimensionMode classes, typical for developers needing precise barcode scanning and quality metrics in batch processing or reporting scenarios.
// Prompt: Load a supported 1D or postal barcode image, use QualitySettings.MaxQuality, set MinimalXDimension to 2, set XDimension to XDimensionMode.UseMinimalXDimension, read barcodes, and output CSV of reading quality.
// Tags: code128, barcode-reading, quality-settings, csv-output, aspose-barcode, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a Code128 barcode, reads it with maximum quality settings,
/// and outputs the reading results in CSV format.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a temporary directory for the sample barcode image
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Full path for the generated barcode image
        string barcodePath = Path.Combine(tempDir, "sample.png");

        // Generate a sample Code128 barcode image
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify the image file exists before attempting to read
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found: " + barcodePath);
            return;
        }

        // Prepare the reader with the required decode type (Code128)
        BaseDecodeType decodeType = DecodeType.Code128;
        using (var reader = new BarCodeReader(barcodePath, decodeType))
        {
            // Apply the MaxQuality preset for the highest reading accuracy
            reader.QualitySettings = QualitySettings.MaxQuality;

            // Configure XDimension mode to use the minimal X dimension and set the minimal value
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 2f;

            // Read barcodes from the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // Output CSV header
            Console.WriteLine("FileName,CodeType,CodeText,ReadingQuality");

            // Output each result as a CSV line
            foreach (BarCodeResult result in results)
            {
                string line = string.Format("{0},{1},{2},{3}",
                    Path.GetFileName(barcodePath),
                    result.CodeTypeName,
                    result.CodeText,
                    result.ReadingQuality);
                Console.WriteLine(line);
            }
        }

        // Clean up temporary files
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempDir);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}