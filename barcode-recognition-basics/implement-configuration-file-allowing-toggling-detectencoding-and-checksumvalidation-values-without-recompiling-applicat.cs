// Title: Barcode generation and reading with configurable detection settings
// Description: Demonstrates generating a QR code, saving it as PNG, and reading it back while using a configuration file to toggle DetectEncoding and ChecksumValidation without recompiling.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them. Developers often need to adjust settings such as DetectEncoding and ChecksumValidation at runtime, and this pattern illustrates how to externalize those options in a simple configuration file for flexible deployment.
// Prompt: Implement a configuration file allowing toggling DetectEncoding and ChecksumValidation values without recompiling the application.
// Tags: qr,barcode,generation,recognition,configuration,detectencoding,checksumvalidation,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Sample program that generates a QR barcode, reads it back, and applies runtime-configurable
/// detection settings (DetectEncoding and ChecksumValidation) from a plain‑text configuration file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // 1. Load or create configuration file with default settings.
        // ------------------------------------------------------------
        string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "barcodeConfig.txt");
        if (!File.Exists(configPath))
        {
            // Create a default config file if none exists.
            File.WriteAllText(configPath,
                "DetectEncoding=true\r\nChecksumValidation=Default");
        }

        // ------------------------------------------------------------
        // 2. Parse configuration values.
        // ------------------------------------------------------------
        bool detectEncoding = true;
        ChecksumValidation checksumValidation = ChecksumValidation.Default;

        foreach (string line in File.ReadAllLines(configPath))
        {
            if (string.IsNullOrWhiteSpace(line) || !line.Contains("="))
                continue; // Skip empty or malformed lines.

            string[] parts = line.Split(new[] { '=' }, 2);
            string key = parts[0].Trim();
            string value = parts[1].Trim();

            if (key.Equals("DetectEncoding", StringComparison.OrdinalIgnoreCase))
            {
                bool.TryParse(value, out detectEncoding);
            }
            else if (key.Equals("ChecksumValidation", StringComparison.OrdinalIgnoreCase))
            {
                if (Enum.TryParse<ChecksumValidation>(value, true, out var parsed))
                    checksumValidation = parsed;
            }
        }

        // ------------------------------------------------------------
        // 3. Generate a sample QR barcode and save it as a PNG file.
        // ------------------------------------------------------------
        string barcodePath = Path.Combine(Path.GetTempPath(), "sampleQR.png");
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "مثال"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4; // Set module size.
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // 4. Read the barcode using the settings from the configuration file.
        // ------------------------------------------------------------
        BaseDecodeType decodeType = DecodeType.QR;
        using (BarCodeReader reader = new BarCodeReader(barcodePath, decodeType))
        {
            // Apply runtime-configurable settings.
            reader.BarcodeSettings.DetectEncoding = detectEncoding;
            reader.BarcodeSettings.ChecksumValidation = checksumValidation;

            // Iterate through all detected barcodes (only one in this case).
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
            }
        }

        // ------------------------------------------------------------
        // 5. Clean up the generated image file (optional).
        // ------------------------------------------------------------
        if (File.Exists(barcodePath))
        {
            try { File.Delete(barcodePath); } catch { /* Ignored */ }
        }
    }
}