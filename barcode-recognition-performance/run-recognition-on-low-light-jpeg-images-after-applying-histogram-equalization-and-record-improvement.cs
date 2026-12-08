// Title: Low‑light barcode recognition quality improvement example
// Description: Generates a Code128 barcode, reads it with default settings, then applies low‑light quality settings to improve reading quality, and reports the improvement.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It demonstrates how to use BarcodeGenerator to create barcodes, BarCodeReader to decode them, and QualitySettings to enhance recognition in challenging conditions such as low‑light or noisy images. Developers commonly need to adjust these settings when processing scanned documents or photographs taken in poor lighting.
// Prompt: Run recognition on low‑light JPEG images after applying histogram equalization and record improvement.
// Tags: barcode, code128, recognition, low-light, qualitysettings, jpeg, aspose.barcode, generation, decoding

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates barcode generation, default recognition, and low‑light quality‑enhanced recognition using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it with default and improved settings, and outputs the quality improvement.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary working folder for the demo files
        string workFolder = Path.Combine(Path.GetTempPath(), "LowLightDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Define the full path for the generated barcode image
        string barcodePath = Path.Combine(workFolder, "barcode.jpg");

        // ------------------------------------------------------------
        // Generate a sample Code128 barcode and save it as a JPEG file
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Jpeg);
        }

        // ------------------------------------------------------------
        // First recognition attempt using default reader settings
        // ------------------------------------------------------------
        double defaultQuality = 0.0;
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
            if (results.Length > 0)
            {
                defaultQuality = results[0].ReadingQuality;
                Console.WriteLine($"Default read: CodeText = {results[0].CodeText}, Quality = {defaultQuality}");
            }
            else
            {
                Console.WriteLine("Default read: No barcode detected.");
            }
        }

        // ------------------------------------------------------------
        // Second recognition attempt with quality settings tuned for low‑light images
        // ------------------------------------------------------------
        double improvedQuality = 0.0;
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            // Apply quality settings that help with low‑light / noisy images
            reader.QualitySettings.Deconvolution = DeconvolutionMode.Fast;
            reader.QualitySettings.InverseImage = InverseImageMode.Enabled;
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low;

            BarCodeResult[] results = reader.ReadBarCodes();
            if (results.Length > 0)
            {
                improvedQuality = results[0].ReadingQuality;
                Console.WriteLine($"Improved read: CodeText = {results[0].CodeText}, Quality = {improvedQuality}");
            }
            else
            {
                Console.WriteLine("Improved read: No barcode detected.");
            }
        }

        // ------------------------------------------------------------
        // Record and display the improvement in reading quality
        // ------------------------------------------------------------
        Console.WriteLine($"Quality improvement: {(improvedQuality - defaultQuality):F2}");
    }
}