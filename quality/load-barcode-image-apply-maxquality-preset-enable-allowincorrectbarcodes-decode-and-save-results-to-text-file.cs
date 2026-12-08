// Title: Decode Barcode with MaxQuality Settings and Save Results
// Description: Loads a barcode image, applies the MaxQuality preset with AllowIncorrectBarcodes enabled, decodes it, and writes the decoded data to a text file.
// Category-Description: This example demonstrates Aspose.BarCode's barcode recognition capabilities, focusing on quality settings. It shows how to configure the QualitySettings object (using the MaxQuality preset and AllowIncorrectBarcodes flag) to improve decoding reliability for challenging images. Developers working with barcode scanning, image preprocessing, or batch processing often need to tweak these settings to handle imperfect or damaged barcodes efficiently.
// Prompt: Load a barcode image, apply MaxQuality preset, enable AllowIncorrectBarcodes, decode, and save results to a text file.
// Tags: barcode, decoding, maxquality, allowincorrectbarcodes, aspose.barcode, png, txt

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates loading a barcode image, configuring high‑quality recognition settings,
/// decoding the barcode, and persisting the results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a sample barcode, reads it with
    /// MaxQuality settings, and writes the decoded information to a file.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Paths for the generated barcode image and the result text file
        string barcodeImagePath = Path.Combine(tempFolder, "sample.png");
        string resultTextPath = Path.Combine(tempFolder, "result.txt");

        // Generate a sample barcode image (Code128, value "123456")
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            generator.Save(barcodeImagePath, BarCodeImageFormat.Png);
        }

        // Verify the image exists before attempting to read
        if (!File.Exists(barcodeImagePath))
        {
            Console.WriteLine("Barcode image not found: " + barcodeImagePath);
            return;
        }

        // Read and decode the barcode with MaxQuality preset and AllowIncorrectBarcodes enabled
        using (BarCodeReader reader = new BarCodeReader(barcodeImagePath, DecodeType.AllSupportedTypes))
        {
            // Apply the MaxQuality preset to improve recognition accuracy
            reader.QualitySettings = QualitySettings.MaxQuality;

            // Enable recognition of barcodes that may be slightly damaged or malformed
            reader.QualitySettings.AllowIncorrectBarcodes = true;

            // Perform the decoding operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Prepare output lines in "CodeType:CodeText" format
            string[] outputLines = new string[results.Length];
            for (int i = 0; i < results.Length; i++)
            {
                outputLines[i] = $"{results[i].CodeTypeName}:{results[i].CodeText}";
            }

            // Save results to a text file
            File.WriteAllLines(resultTextPath, outputLines);
        }

        Console.WriteLine("Decoding completed. Results saved to:");
        Console.WriteLine(resultTextPath);
    }
}