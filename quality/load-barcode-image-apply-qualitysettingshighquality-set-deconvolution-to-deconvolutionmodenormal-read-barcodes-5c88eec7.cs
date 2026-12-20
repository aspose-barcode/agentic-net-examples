// Title: Read barcode with high-quality settings and generate a detailed text report
// Description: Demonstrates loading a barcode image, applying Aspose.BarCode high‑quality recognition settings with normal deconvolution, reading all supported symbologies, and exporting the results to a TXT file.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, showcasing how to configure QualitySettings, DeconvolutionMode, and use BarCodeReader to extract barcode data. Typical use cases include batch processing of scanned images, improving read accuracy, and generating audit logs. Developers often need to adjust quality presets and output detailed reports for downstream systems.
// Prompt: Load a barcode image, apply QualitySettings.HighQuality, set Deconvolution to DeconvolutionMode.Normal, read barcodes, and write detailed report to TXT.
// Tags: barcode, code128, recognition, highquality, deconvolution, txt, aspose.barcode, aspose.drawing

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation, high‑quality recognition, and report creation.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode, reads it with high‑quality settings,
    /// and writes a detailed recognition report to a text file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the barcode image and the resulting report
        string barcodePath = Path.Combine(tempFolder, "sample_barcode.png");
        string reportPath = Path.Combine(tempFolder, "barcode_report.txt");

        // Generate a sample Code128 barcode image
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Prepare a StringBuilder to accumulate the report content
        var reportBuilder = new StringBuilder();
        reportBuilder.AppendLine("Barcode Recognition Report");
        reportBuilder.AppendLine($"Image: {barcodePath}");
        reportBuilder.AppendLine($"Timestamp: {DateTime.Now}");
        reportBuilder.AppendLine(new string('-', 40));

        // Read barcodes using high‑quality settings and normal deconvolution
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            // Apply the high‑quality preset
            reader.QualitySettings = QualitySettings.HighQuality;

            // Set deconvolution mode to normal for better image preprocessing
            reader.QualitySettings.Deconvolution = DeconvolutionMode.Normal;

            // Perform the recognition operation
            BarCodeResult[] results = reader.ReadBarCodes();

            reportBuilder.AppendLine($"Barcodes detected: {results.Length}");
            foreach (BarCodeResult result in results)
            {
                reportBuilder.AppendLine($"Code Type : {result.CodeTypeName}");
                reportBuilder.AppendLine($"Code Text : {result.CodeText}");
                reportBuilder.AppendLine($"Reading Quality : {result.ReadingQuality}");

                // Include region information of the detected barcode
                RectangleF rect = result.Region.Rectangle;
                reportBuilder.AppendLine($"Region - X:{rect.X}, Y:{rect.Y}, Width:{rect.Width}, Height:{rect.Height}");
                reportBuilder.AppendLine($"Orientation Angle : {result.Region.Angle}");
                reportBuilder.AppendLine(new string('-', 20));
            }
        }

        // Write the assembled report to a text file
        File.WriteAllText(reportPath, reportBuilder.ToString());

        // Output the locations of the generated files for verification
        Console.WriteLine("Barcode image saved to: " + barcodePath);
        Console.WriteLine("Report written to: " + reportPath);
    }
}