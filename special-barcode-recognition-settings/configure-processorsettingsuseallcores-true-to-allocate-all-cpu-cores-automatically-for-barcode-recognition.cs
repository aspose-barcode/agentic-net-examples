// Title: Barcode Generation and Multi-Core Recognition Example
// Description: Demonstrates generating a Code128 barcode image and configuring Aspose.BarCode to use all CPU cores for faster recognition.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader with ProcessorSettings to enable multi‑core processing. Developers commonly need to generate barcodes, then read them efficiently in high‑throughput scenarios, making use of the ProcessorSettings API to maximize performance.
// Prompt: Configure ProcessorSettings.UseAllCores true to allocate all CPU cores automatically for barcode recognition.
// Tags: barcode generation, barcode recognition, multithreading, useallcores, code128, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode generation and recognition using all CPU cores.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a Code128 barcode, configures multi‑core processing,
    /// reads the barcode, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define the full path for the barcode image
        string imagePath = Path.Combine(tempDir, "barcode.png");

        // Generate a sample Code128 barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Enable the use of all CPU cores for barcode recognition
        BarCodeReader.ProcessorSettings.UseAllCores = true;

        // Read the barcode from the generated image using the configured settings
        using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
        {
            var results = reader.ReadBarCodes();
            foreach (var result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Attempt to delete the temporary files and directory; ignore any errors
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempDir);
        }
        catch
        {
            // Cleanup errors are intentionally ignored
        }
    }
}