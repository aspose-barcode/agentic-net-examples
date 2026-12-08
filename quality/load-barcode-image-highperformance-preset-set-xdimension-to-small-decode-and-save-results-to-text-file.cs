// Title: Decode barcode using HighPerformance preset and Small XDimension
// Description: Demonstrates loading a generated barcode image, applying the HighPerformance quality preset with a Small XDimension mode, decoding the barcode, and writing the results to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition and generation category, showcasing how to configure QualitySettings (HighPerformance preset and XDimensionMode) for fast decoding. It uses BarcodeGenerator, BarCodeReader, and related classes, typical for scenarios where performance and memory usage are critical, such as bulk scanning or real‑time processing. Developers often need to adjust these settings to balance speed and accuracy.
// Prompt: Load a barcode image, HighPerformance preset, set XDimension to Small, decode, and save results to a text file.
// Tags: barcode, decode, highperformance, xdimension, textfile, aspose.barcode, generation, recognition, code128

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a barcode, decodes it using high‑performance settings,
/// and writes the decoded information to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare temporary directory and file paths for the barcode image
        // and the decoding result text file.
        // --------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(tempDir);
        string imagePath = Path.Combine(tempDir, "sample_barcode.png");
        string resultPath = Path.Combine(tempDir, "decode_results.txt");

        // --------------------------------------------------------------------
        // Generate a sample Code128 barcode image and save it as PNG.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Parameters.Barcode.BarColor = Color.Black;
            generator.Parameters.BackColor = Color.White;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Verify that the barcode image was created before attempting to decode.
        // --------------------------------------------------------------------
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // --------------------------------------------------------------------
        // Decode the barcode using the HighPerformance preset and Small XDimension.
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Apply the HighPerformance quality preset.
            reader.QualitySettings = QualitySettings.HighPerformance;

            // Set the XDimension mode to Small for finer module size handling.
            reader.QualitySettings.XDimension = XDimensionMode.Small;

            // Perform the decoding operation.
            var results = reader.ReadBarCodes();

            // ----------------------------------------------------------------
            // Write decoding results to a text file.
            // ----------------------------------------------------------------
            using (var writer = new StreamWriter(resultPath, false))
            {
                if (results.Length == 0)
                {
                    writer.WriteLine("No barcodes detected.");
                }
                else
                {
                    foreach (var result in results)
                    {
                        writer.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                    }
                }
            }
        }

        Console.WriteLine($"Decoding completed. Results saved to: {resultPath}");
    }
}