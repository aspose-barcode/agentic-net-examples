// Title: Read a Code128 barcode with normal quality settings and generate a quality report
// Description: This example loads a generated Code128 barcode image, applies normal quality settings with minimal X‑dimension, reads the barcode, and writes a detailed quality report to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition with quality presets. It uses BarCodeReader, QualitySettings, and XDimensionMode to control scanning precision. Typical use cases include validating barcode image quality, extracting barcode data, and producing diagnostic reports for 1D barcodes. Developers working on barcode verification or automated scanning pipelines often need such examples.
// Prompt: Load a supported 1D or postal barcode image, set QualitySettings.NormalQuality, set XDimension to XDimensionMode.UseMinimalXDimension, set MinimalXDimension to 3, read barcodes, and save quality report to TXT.
// Tags: code128, barcode recognition, quality settings, txt report, aspose.barcode, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates loading a barcode image, configuring quality settings,
/// reading the barcode, and saving a quality report to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it with specific
    /// quality parameters, and writes a diagnostic report.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the barcode image and the quality report
        string barcodePath = Path.Combine(tempFolder, "sample.png");
        string reportPath = Path.Combine(tempFolder, "quality_report.txt");

        // Generate a sample Code128 barcode image and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Set the decode type to match the generated barcode
        BaseDecodeType decodeType = DecodeType.Code128;

        // Initialize the reader with the image path and decode type
        using (BarCodeReader reader = new BarCodeReader(barcodePath, decodeType))
        {
            // Apply normal quality preset and configure XDimension handling
            reader.QualitySettings = QualitySettings.NormalQuality;
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 3f;

            // Perform barcode recognition
            BarCodeResult[] results = reader.ReadBarCodes();

            // Build the quality report content
            using (StringWriter sw = new StringWriter())
            {
                sw.WriteLine($"Barcode image: {barcodePath}");
                sw.WriteLine($"Recognition preset: NormalQuality");
                sw.WriteLine($"XDimension mode: UseMinimalXDimension");
                sw.WriteLine($"MinimalXDimension: 3");
                sw.WriteLine($"Barcodes found: {results.Length}");
                sw.WriteLine();

                // Append details for each recognized barcode
                foreach (BarCodeResult result in results)
                {
                    sw.WriteLine($"Type: {result.CodeTypeName}");
                    sw.WriteLine($"Text: {result.CodeText}");
                    sw.WriteLine($"ReadingQuality: {result.ReadingQuality}");
                    sw.WriteLine();
                }

                // Save the report to a text file
                File.WriteAllText(reportPath, sw.ToString());
            }
        }

        // Inform the user where the report was saved
        Console.WriteLine($"Quality report saved to: {reportPath}");
    }
}