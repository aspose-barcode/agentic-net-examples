// Title: Read JPEG barcode with high-quality preset
// Description: Demonstrates creating a BarCodeReader for a JPEG image and applying the HighQuality preset to balance speed and accuracy.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, showcasing how to use BarCodeReader with QualitySettings. It highlights typical use cases such as reading barcodes from image files, configuring performance presets, and handling multiple symbologies. Developers often need to quickly decode barcodes from various image formats while optimizing for speed or quality.
// Prompt: Create a BarCodeReader instance that reads JPEG images and applies HighQuality preset for balanced speed.
// Tags: barcode, barcode recognition, jpeg, highquality, qualitysettings, aspnet, aspnetcore, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a Code128 barcode, saves it as a JPEG,
/// and then reads it back using a high‑quality preset for balanced speed.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode image, reads it,
    /// outputs the decoded values, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the sample image
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarCodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "sample.jpg");

        // Generate a sample Code128 barcode and save it as a JPEG file
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Jpeg);
        }

        // Verify that the image file was created before attempting to read it
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found.");
            return;
        }

        // Initialize the reader for the JPEG image, supporting all barcode types
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AllSupportedTypes))
        {
            // Apply the HighQuality preset to balance speed and recognition accuracy
            reader.QualitySettings = QualitySettings.HighQuality;

            // Perform the barcode detection
            var results = reader.ReadBarCodes();
            Console.WriteLine($"Barcodes read: {results.Length}");

            // Output each detected barcode's type and text
            foreach (var result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Attempt to delete the temporary files and folder; ignore any errors
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Cleanup errors are non‑critical for this demo
        }
    }
}