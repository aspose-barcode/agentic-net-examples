// Title: QR Code Detection Speed Test with UseMinimalXDimension Option
// Description: Demonstrates measuring the time required to detect a QR code when the UseMinimalXDimension setting is disabled versus enabled.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on performance tuning of QR code detection. It showcases the BarCodeReader class, QualitySettings.XDimension, and MinimalXDimension properties, which developers commonly adjust to balance detection speed and accuracy in high‑throughput scanning scenarios.
// Prompt: Evaluate QR code detection speed when UseMinimalXDimension is disabled versus enabled.
// Tags: qr code, detection speed, useminimalxdimension, barcoderecognition, performance, aspose.barcode

using System;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Provides a simple performance comparison for QR code detection with different X‑dimension settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a QR code image, measures detection time with and without UseMinimalXDimension, and outputs the results.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the test files
        string tempDir = Path.Combine(Path.GetTempPath(), "QrSpeedTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string qrFile = Path.Combine(tempDir, "qr.png");

        // Generate a QR code image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Aspose QR Speed Test"))
        {
            generator.Save(qrFile, BarCodeImageFormat.Png);
        }

        // Measure detection time with UseMinimalXDimension disabled (Normal mode)
        long timeNormal = MeasureReadTime(qrFile, XDimensionMode.Normal, false, out int countNormal);

        // Measure detection time with UseMinimalXDimension enabled
        long timeMinimal = MeasureReadTime(qrFile, XDimensionMode.UseMinimalXDimension, true, out int countMinimal);

        // Output the performance results
        Console.WriteLine($"UseMinimalXDimension disabled: Time = {timeNormal} ms, Barcodes read = {countNormal}");
        Console.WriteLine($"UseMinimalXDimension enabled : Time = {timeMinimal} ms, Barcodes read = {countMinimal}");

        // Clean up temporary files and folder
        try
        {
            if (File.Exists(qrFile))
                File.Delete(qrFile);
            Directory.Delete(tempDir, true);
        }
        catch
        {
            // Suppress any cleanup exceptions
        }
    }

    /// <summary>
    /// Measures the time required to read barcodes from an image using specified X‑dimension settings.
    /// </summary>
    /// <param name="imagePath">Path to the image containing the barcode.</param>
    /// <param name="mode">The XDimensionMode to apply.</param>
    /// <param name="setMinimal">Indicates whether MinimalXDimension should be set.</param>
    /// <param name="barcodesRead">Outputs the number of barcodes detected.</param>
    /// <returns>Elapsed time in milliseconds.</returns>
    static long MeasureReadTime(string imagePath, XDimensionMode mode, bool setMinimal, out int barcodesRead)
    {
        Stopwatch sw = new Stopwatch();

        // Initialize the barcode reader for QR codes
        using (var reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            // Apply the requested X‑dimension mode
            reader.QualitySettings.XDimension = mode;

            // Optionally set MinimalXDimension to a low value for faster detection
            if (setMinimal)
            {
                reader.QualitySettings.MinimalXDimension = 1f;
            }

            // Start timing, read barcodes, then stop timing
            sw.Start();
            BarCodeResult[] results = reader.ReadBarCodes();
            sw.Stop();

            // Return the count of detected barcodes
            barcodesRead = results?.Length ?? 0;
        }

        return sw.ElapsedMilliseconds;
    }
}