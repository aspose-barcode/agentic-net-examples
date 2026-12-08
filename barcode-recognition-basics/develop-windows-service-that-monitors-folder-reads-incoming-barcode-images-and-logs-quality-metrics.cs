// Title: Generate, Read, and Log Barcode Quality Metrics in a Temporary Folder
// Description: This example creates barcode images, reads them using Aspose.BarCode, and logs quality metrics such as reading quality and region data to a text file.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition APIs, covering BarcodeGenerator, BarCodeReader, quality settings, and logging. Useful for developers building services that need to validate barcode image quality, such as monitoring folders for incoming scans. The example showcases key classes like BarcodeGenerator, BarCodeReader, and BarcodeQualityMode, typical for quality‑assessment scenarios.
// Prompt: Develop a Windows service that monitors a folder, reads incoming barcode images, and logs quality metrics.
// Tags: barcode generation, barcode recognition, quality metrics, qrcode, code128, datamatrix, aspose.barcode, c#

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates creating barcode images, reading them, and logging quality metrics.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demo. Generates sample barcodes, reads them, and writes a quality log.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // 1. Create a unique temporary folder for the demo files.
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // --------------------------------------------------------------------
        // 2. Define sample barcode data (type, text, and target file path).
        // --------------------------------------------------------------------
        var samples = new[]
        {
            new { Encode = EncodeTypes.QR, Text = "https://example.com", File = Path.Combine(tempFolder, "qr.png") },
            new { Encode = EncodeTypes.Code128, Text = "ABC123456", File = Path.Combine(tempFolder, "code128.png") },
            new { Encode = EncodeTypes.DataMatrix, Text = "DataMatrixSample", File = Path.Combine(tempFolder, "datamatrix.png") }
        };

        // --------------------------------------------------------------------
        // 3. Generate barcode images using BarcodeGenerator.
        // --------------------------------------------------------------------
        foreach (var sample in samples)
        {
            using (var generator = new BarcodeGenerator(sample.Encode, sample.Text))
            {
                // Simple visual settings for consistent output.
                generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
                generator.Parameters.BackColor = Aspose.Drawing.Color.White;
                generator.Parameters.Resolution = 300f;
                generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;
                generator.Parameters.ImageWidth.Pixels = 300f;
                generator.Parameters.ImageHeight.Pixels = 300f;

                // Save the generated barcode as a PNG file.
                generator.Save(sample.File, BarCodeImageFormat.Png);
            }
        }

        // --------------------------------------------------------------------
        // 4. Prepare the quality log file.
        // --------------------------------------------------------------------
        string logPath = Path.Combine(tempFolder, "quality_log.txt");
        File.WriteAllText(logPath, $"Barcode quality log - {DateTime.Now}\n\n");

        // --------------------------------------------------------------------
        // 5. Process each generated image: read barcodes and log quality data.
        // --------------------------------------------------------------------
        foreach (var sample in samples)
        {
            // Verify that the image file exists before attempting to read it.
            if (!File.Exists(sample.File))
            {
                File.AppendAllText(logPath, $"File not found: {sample.File}\n");
                continue;
            }

            try
            {
                // Initialize the reader for all supported barcode types.
                using (var reader = new BarCodeReader(sample.File, DecodeType.AllSupportedTypes))
                {
                    // Configure quality‑related settings.
                    reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Normal;
                    reader.QualitySettings.Deconvolution = DeconvolutionMode.Fast;
                    reader.QualitySettings.AllowIncorrectBarcodes = true;

                    // Perform the recognition.
                    var results = reader.ReadBarCodes();

                    // If no barcodes were detected, log the information.
                    if (results.Length == 0)
                    {
                        File.AppendAllText(logPath, $"No barcode detected in file: {sample.File}\n");
                        continue;
                    }

                    // Log details for each detected barcode.
                    foreach (var result in results)
                    {
                        var regionRect = result.Region.Rectangle;
                        string entry = $"File: {Path.GetFileName(sample.File)}\n" +
                                       $"  Symbology: {result.CodeTypeName}\n" +
                                       $"  CodeText: {result.CodeText}\n" +
                                       $"  ReadingQuality: {result.ReadingQuality:F2}\n" +
                                       $"  Region: X={regionRect.X}, Y={regionRect.Y}, W={regionRect.Width}, H={regionRect.Height}\n" +
                                       $"  Angle: {result.Region.Angle}\n\n";
                        File.AppendAllText(logPath, entry);
                    }
                }
            }
            catch (ArgumentException ex)
            {
                // Handle image loading failures or unsupported formats.
                File.AppendAllText(logPath, $"Error processing file {sample.File}: {ex.Message}\n");
            }
        }

        // --------------------------------------------------------------------
        // 6. Inform the user where the log file was created.
        // --------------------------------------------------------------------
        Console.WriteLine($"Processing complete. Log file created at: {logPath}");
    }
}