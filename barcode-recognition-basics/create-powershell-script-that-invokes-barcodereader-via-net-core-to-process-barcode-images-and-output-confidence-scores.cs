// Title: Generate and read a barcode image, then output confidence scores
// Description: This example creates a QR code image (if none provided), generates a PowerShell script to invoke the program, and uses BarCodeReader to decode the barcode and display confidence scores.
// Category-Description: Demonstrates Aspose.BarCode barcode generation and recognition in .NET Core. It shows how to use BarcodeGenerator to create a barcode, BarCodeReader with DecodeType.AllSupportedTypes for detection, and accesses result properties such as Confidence and ReadingQuality. Developers working with barcode scanning, automation scripts, or CI pipelines often need to generate sample images and programmatically read them, making this pattern useful for testing and integration scenarios.
// Prompt: Create a PowerShell script that invokes BarCodeReader via .NET Core to process barcode images and output confidence scores.
// Tags: barcode generation, barcode recognition, confidence score, powershell, .net core, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a barcode, creating a PowerShell script to invoke the reader,
/// and printing barcode type, text, confidence, and reading quality.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional image path argument; otherwise generates a QR code,
    /// writes a PowerShell script to call this executable, and reads the barcode displaying confidence scores.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument may be a path to an existing barcode image.</param>
    static void Main(string[] args)
    {
        string imagePath;

        // Determine the barcode image to process: use provided path or generate a sample QR code.
        if (args.Length > 0 && File.Exists(args[0]))
        {
            imagePath = args[0];
        }
        else
        {
            // Create a temporary directory for the sample image and PowerShell script.
            string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);
            imagePath = Path.Combine(tempDir, "sample.png");

            // Generate a QR code image with sample text.
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
            {
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }

            // Build a PowerShell script that calls this executable with the generated image.
            string exePath = System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName;
            string scriptPath = Path.Combine(tempDir, "ReadBarcode.ps1");
            string scriptContent = $"$exePath = \"{exePath}\"{Environment.NewLine}& $exePath \"{imagePath}\"";
            File.WriteAllText(scriptPath, scriptContent);
            Console.WriteLine($"Generated PowerShell script at: {scriptPath}");
        }

        // Verify that the image file exists before attempting to read it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for all supported symbologies.
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Configure quality settings: disallow incorrect barcodes.
            reader.QualitySettings.AllowIncorrectBarcodes = false;

            BarCodeResult[] results;
            try
            {
                // Attempt to read all barcodes from the image.
                results = reader.ReadBarCodes();
            }
            catch (RecognitionAbortedException ex)
            {
                Console.WriteLine($"Recognition aborted: {ex.Message}");
                return;
            }

            // If no barcodes were detected, inform the user.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcodes detected.");
                return;
            }

            // Output details for each detected barcode, including confidence scores.
            foreach (var result in results)
            {
                Console.WriteLine($"Type: {result.CodeTypeName}");
                Console.WriteLine($"Text: {result.CodeText}");
                Console.WriteLine($"Confidence: {result.Confidence}");
                Console.WriteLine($"ReadingQuality: {result.ReadingQuality}");
                Console.WriteLine();
            }
        }
    }
}