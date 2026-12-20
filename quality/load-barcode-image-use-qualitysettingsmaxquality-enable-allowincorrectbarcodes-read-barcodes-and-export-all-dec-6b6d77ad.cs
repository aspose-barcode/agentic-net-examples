// Title: Read barcodes from an image with maximum quality and export to TXT
// Description: Demonstrates loading a barcode image, configuring high‑quality recognition, allowing incorrect barcodes, and writing each decoded text with its confidence score to a text file.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, showcasing how to use BarCodeReader with QualitySettings, DecodeType, and result export. Developers often need to process scanned images, adjust recognition quality, tolerate imperfect barcodes, and persist decoded data for reporting or further analysis. The snippet highlights key classes such as BarCodeReader, QualitySettings, BarCodeResult, and common use cases like batch scanning and confidence‑based filtering.
// Prompt: Load a barcode image, use QualitySettings.MaxQuality, enable AllowIncorrectBarcodes, read barcodes, and export all decoded texts with confidence to TXT.
// Tags: barcode, code128, read, export, txt, qualitysettings, allowincorrectbarcodes, aspose.barcode, csharp, example

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates barcode generation, high‑quality recognition, and exporting decoded results.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a sample Code128 barcode, reads it with maximum quality settings,
    /// allows incorrect barcodes, and writes each decoded text with confidence to a TXT file.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary directory for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define paths for the generated image and the output text file
        string imagePath = Path.Combine(tempDir, "sample.png");
        string outputTxt = Path.Combine(tempDir, "decoded.txt");

        // Generate a sample Code128 barcode image
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read barcodes using the highest quality settings and allow incorrect barcodes
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            reader.QualitySettings = QualitySettings.MaxQuality;
            reader.QualitySettings.AllowIncorrectBarcodes = true;

            // Perform the recognition
            BarCodeResult[] results = reader.ReadBarCodes();

            // Export each decoded text together with its confidence value to a TXT file
            using (var writer = new StreamWriter(outputTxt, false))
            {
                foreach (BarCodeResult result in results)
                {
                    string line = $"{result.CodeText}\t{result.Confidence}";
                    writer.WriteLine(line);
                }
            }

            Console.WriteLine($"Decoded {results.Length} barcode(s). Output written to: {outputTxt}");
        }

        // Cleanup (optional): uncomment the line below to delete temporary files after execution
        // Directory.Delete(tempDir, true);
    }
}