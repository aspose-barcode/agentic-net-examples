// Title: Gaussian Blur Removal Preprocessing for QR Barcode Detection
// Description: Demonstrates generating a QR barcode image and then reading it both with and without Gaussian blur removal preprocessing to compare detection performance.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding, and QualitySettings with DeconvolutionMode to apply image preprocessing. Typical scenarios include improving read accuracy on blurred images, benchmarking preprocessing impact, and preparing images for robust barcode scanning in automated workflows.
// Prompt: Preprocess input images with Gaussian blur removal before barcode detection to assess performance impact.
// Tags: qr, barcode, gaussian blur, deconvolution, preprocessing, generation, recognition, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Sample program that generates a QR barcode, then reads it with optional Gaussian blur removal preprocessing.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates a QR barcode, reads it without preprocessing, then reads it with fast deconvolution,
    /// and finally cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary working folder
        string workFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Define the path for the generated barcode image
        string barcodePath = Path.Combine(workFolder, "sample.png");

        // Generate a QR barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Test123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to generate barcode image.");
            return;
        }

        // Read the barcode without any preprocessing
        Console.WriteLine("Reading without preprocessing:");
        ReadAndReport(barcodePath, useDeconvolution: false);

        // Read the barcode with Gaussian blur removal (fast deconvolution)
        Console.WriteLine("\nReading with Gaussian blur removal (Deconvolution Fast):");
        ReadAndReport(barcodePath, useDeconvolution: true);

        // Clean up temporary files and folder
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(workFolder);
        }
        catch
        {
            // Suppress any cleanup errors
        }
    }

    /// <summary>
    /// Reads a barcode image and optionally applies Gaussian blur removal preprocessing.
    /// </summary>
    /// <param name="imagePath">Full path to the barcode image file.</param>
    /// <param name="useDeconvolution">If true, enables fast deconvolution preprocessing.</param>
    static void ReadAndReport(string imagePath, bool useDeconvolution)
    {
        // Ensure the image file exists before attempting to read
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for QR codes
        using (var reader = new BarCodeReader(imagePath, DecodeType.QR))
        {
            // Apply high‑performance quality settings and enable fast deconvolution when requested
            if (useDeconvolution)
            {
                reader.QualitySettings = QualitySettings.HighPerformance;
                reader.QualitySettings.Deconvolution = DeconvolutionMode.Fast;
            }

            // Perform barcode detection
            BarCodeResult[] results = reader.ReadBarCodes();

            // Report if no barcodes were found
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Output details for each detected barcode
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"Code Text: {result.CodeText}");
                Console.WriteLine($"Symbology: {result.CodeTypeName}");
                Console.WriteLine($"Reading Quality: {result.ReadingQuality}");
            }
        }
    }
}