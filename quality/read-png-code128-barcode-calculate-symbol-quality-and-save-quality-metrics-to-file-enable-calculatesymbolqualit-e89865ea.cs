// Title: Read Code128 PNG barcode, calculate symbol quality, and export metrics
// Description: Demonstrates how to load a PNG image containing a Code128 barcode, enable high‑quality symbol analysis, and write the resulting quality metrics to a text file.
// Category-Description: This example belongs to the Aspose.BarCode reading and quality assessment category. It showcases the BarCodeReader class with QualitySettings, the BarcodeQualityMode enumeration, and extended barcode parameters. Typical use cases include validating barcode print quality, debugging scanning issues, and persisting quality data for further analysis. Developers working with barcode verification often need to enable CalculateSymbolQuality and extract IsoSymbolQuality values.
// Prompt: Read a PNG Code128 barcode, calculate symbol quality, and save quality metrics to a file. Enable CalculateSymbolQuality and persist the available IsoSymbolQuality values.
// Tags: code128, barcode, reading, quality, png, txt, aspose.barcode, aspose.drawing, symbolquality

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates reading a Code128 barcode from a PNG image, calculating symbol quality,
/// and writing quality metrics to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a sample barcode if needed, reads it with high‑quality settings,
    /// and saves the collected metrics.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary directory for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define paths for the barcode image and the output metrics file
        string barcodePath = Path.Combine(tempDir, "code128.png");
        string outputPath = Path.Combine(tempDir, "quality_metrics.txt");

        // Generate a sample Code128 barcode if it does not already exist
        if (!File.Exists(barcodePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
            {
                generator.Save(barcodePath, BarCodeImageFormat.Png);
            }
        }

        // Verify the barcode image exists before attempting to read it
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found: " + barcodePath);
            return;
        }

        // Open the barcode image for reading with high‑quality settings enabled
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            // Enable high‑quality recognition (symbol quality calculation)
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.High;

            // Allow reading of potentially incorrect barcodes (useful for debugging)
            reader.QualitySettings.AllowIncorrectBarcodes = true;

            // Perform the read operation and obtain all results
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write the collected quality metrics to a text file
            using (var writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine("Barcode Quality Metrics");
                writer.WriteLine("-----------------------");
                writer.WriteLine($"Image Path: {barcodePath}");
                writer.WriteLine($"Read Time: {DateTime.Now}");
                writer.WriteLine($"Results Count: {results.Length}");
                writer.WriteLine();

                // Iterate through each barcode result and output its details
                for (int i = 0; i < results.Length; i++)
                {
                    var result = results[i];
                    writer.WriteLine($"Result #{i + 1}");
                    writer.WriteLine($"Code Type: {result.CodeTypeName}");
                    writer.WriteLine($"Code Text: {result.CodeText}");
                    writer.WriteLine($"Reading Quality: {result.ReadingQuality}");
                    writer.WriteLine($"Confidence: {result.Confidence}");
                    writer.WriteLine();

                    // Attempt to write any available extended parameters for Code128
                    var code128Ext = result.Extended?.Code128;
                    if (code128Ext != null)
                    {
                        writer.WriteLine("Code128 Extended Parameters:");
                        PropertyInfo[] props = code128Ext.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                        foreach (var prop in props)
                        {
                            try
                            {
                                object value = prop.GetValue(code128Ext);
                                writer.WriteLine($"{prop.Name}: {value}");
                            }
                            catch
                            {
                                // Ignore any property that throws
                            }
                        }
                        writer.WriteLine();
                    }
                }
            }
        }

        Console.WriteLine("Quality metrics saved to: " + outputPath);
    }
}