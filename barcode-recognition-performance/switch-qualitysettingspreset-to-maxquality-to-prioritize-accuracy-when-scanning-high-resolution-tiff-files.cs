// Title: Barcode Generation and High‑Quality Recognition from TIFF
// Description: Demonstrates generating a Code128 barcode, saving it as a TIFF image, and reading it back using the MaxQuality preset for maximum scanning accuracy.
// Category-Description: This example belongs to the Aspose.BarCode image generation and recognition category. It shows how to use BarcodeGenerator to create barcodes, BarCodeReader with QualitySettings to control scanning precision, and common workflow steps such as temporary file handling. Developers working with barcode imaging, especially when processing high‑resolution TIFF files, often need to balance speed and accuracy; this snippet illustrates the high‑accuracy path.
// Prompt: Switch QualitySettings.Preset to MaxQuality to prioritize accuracy when scanning high‑resolution TIFF files.
// Tags: barcode generation, barcode recognition, tiff, maxquality, code128, aspose.barcode, image processing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode generation, saving to TIFF, and high‑quality recognition using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, saves it as TIFF, reads it back with MaxQuality preset, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Path for the generated TIFF file
        string tiffPath = Path.Combine(tempDir, "sample.tiff");

        // Generate a Code128 barcode and save it as a TIFF image
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ABC123456"))
        {
            generator.Save(tiffPath, BarCodeImageFormat.Tiff);
        }

        // Verify that the TIFF file was created successfully
        if (!File.Exists(tiffPath))
        {
            Console.WriteLine("Failed to create the TIFF file.");
            return;
        }

        // Initialize a barcode reader for the TIFF file, targeting Code128 symbology
        using (var reader = new BarCodeReader(tiffPath, DecodeType.Code128))
        {
            // Switch to MaxQuality for highest accuracy during recognition
            reader.QualitySettings = QualitySettings.MaxQuality;

            // Perform barcode detection
            BarCodeResult[] results = reader.ReadBarCodes();

            // Output the number of barcodes found and their details
            Console.WriteLine($"Barcodes found: {results.Length}");
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"Type: {result.CodeTypeName}, Text: {result.CodeText}, Quality: {result.ReadingQuality}");
            }
        }

        // Attempt to delete the temporary files and directory; ignore any errors
        try
        {
            File.Delete(tiffPath);
            Directory.Delete(tempDir);
        }
        catch
        {
            // Cleanup failures are non‑critical for this demo
        }
    }
}