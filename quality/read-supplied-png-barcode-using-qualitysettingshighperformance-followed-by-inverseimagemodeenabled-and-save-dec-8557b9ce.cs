// Title: Read PNG barcode with high-performance settings and save results to text file
// Description: Demonstrates reading a PNG barcode image using Aspose.BarCode with QualitySettings.HighPerformance and InverseImageMode.Enabled, then writing the decoded information to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to configure quality settings for fast decoding and image inversion. It uses BarCodeReader, QualitySettings, and InverseImageMode to process images, a common task for developers needing high-performance barcode scanning and handling inverted barcodes. Suitable for scenarios such as batch processing of scanned documents or real-time mobile capture.
// Prompt: Read a supplied PNG barcode using QualitySettings.HighPerformance followed by InverseImageMode.Enabled, and save decoded results to a text file.
// Tags: barcode,recognition,highperformance,inverseimage,code128,textfile,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a generated Code128 barcode image with high‑performance and inverse image settings,
/// then writing the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it using configured quality settings,
    /// and saves the decoded data.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "ReadDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated barcode image and the output text file
        string barcodePath = Path.Combine(tempFolder, "sample.png");
        string outputPath = Path.Combine(tempFolder, "decoded.txt");

        // Generate a sample Code128 barcode and save it as a PNG image
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created before attempting to read it
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine($"Barcode image not found: {barcodePath}");
            return;
        }

        // Initialize the barcode reader with all supported decode types
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            // Apply high‑performance quality settings
            reader.QualitySettings = QualitySettings.HighPerformance;
            // Enable image inversion to handle inverted barcodes
            reader.QualitySettings.InverseImage = InverseImageMode.Enabled;

            // Perform the barcode reading operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each decoded result to the output text file
            using (var writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }

            Console.WriteLine($"Decoded {results.Length} barcode(s). Results saved to: {outputPath}");
        }
    }
}