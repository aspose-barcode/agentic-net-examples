// Title: Read QR Barcode with Quality Settings and Export Confidence to Text File
// Description: Demonstrates loading a QR barcode image, applying normal quality settings, enabling complex background handling and deconvolution, reading the barcode, and saving the reading confidence information to a TXT file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create a barcode, BarCodeReader with QualitySettings to improve detection on challenging images, and common post‑processing steps such as extracting reading quality metrics. Developers working with barcode scanning, image preprocessing, or confidence reporting will find these APIs useful for building robust scanning solutions.
// Prompt: Load a barcode image, set QualitySettings.NormalQuality, set ComplexBackground to ComplexBackgroundMode.Enabled and set Deconvolution to DeconvolutionMode.Normal, read barcodes, and export confidence list to TXT.
// Tags: qr, barcode, reading, confidence, txt, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a QR barcode, reads it with specific quality settings,
/// and writes the confidence information to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store generated files.
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the barcode image and the confidence output.
        string barcodePath = Path.Combine(tempFolder, "barcode.png");
        string confidencePath = Path.Combine(tempFolder, "confidence.txt");

        // Generate a sample QR barcode and save it as a PNG image.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleBarcode"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully.
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Initialize the barcode reader for QR codes.
        using (var reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            // Apply the NormalQuality preset, which includes a set of optimizations.
            reader.QualitySettings = QualitySettings.NormalQuality;

            // Enable handling of complex backgrounds and set deconvolution to normal mode.
            reader.QualitySettings.ComplexBackground = ComplexBackgroundMode.Enabled;
            reader.QualitySettings.Deconvolution = DeconvolutionMode.Normal;

            // Perform the barcode recognition.
            BarCodeResult[] results = reader.ReadBarCodes();

            // Collect confidence information for each detected barcode.
            var lines = new System.Collections.Generic.List<string>();
            foreach (BarCodeResult result in results)
            {
                string line = $"CodeText: {result.CodeText}, CodeType: {result.CodeTypeName}, ReadingQuality: {result.ReadingQuality}";
                lines.Add(line);
                Console.WriteLine(line);
            }

            // Write the confidence list to a TXT file.
            File.WriteAllLines(confidencePath, lines);
        }

        Console.WriteLine($"Confidence list saved to: {confidencePath}");
    }
}