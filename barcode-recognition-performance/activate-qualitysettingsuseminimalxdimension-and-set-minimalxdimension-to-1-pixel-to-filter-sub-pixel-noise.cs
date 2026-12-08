// Title: Barcode Generation and Recognition with Minimal XDimension Filtering
// Description: Demonstrates generating a Code128 barcode, saving it as PNG, and recognizing it while filtering sub‑pixel noise using QualitySettings.UseMinimalXDimension.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator to create barcodes and BarCodeReader with QualitySettings to improve detection accuracy. Developers commonly use these APIs to produce barcodes for labeling and to read them from images, often needing to adjust settings like MinimalXDimension to handle noisy scans.
// Prompt: Activate QualitySettings.UseMinimalXDimension and set MinimalXDimension to 1 pixel to filter sub‑pixel noise.
// Tags: barcode, code128, generation, recognition, minimalxdimension, noise-filter, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a Code128 barcode, saves it as PNG, and reads it using minimal XDimension settings to suppress sub‑pixel noise.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the sample. Creates a temporary folder, generates a barcode image, reads it with noise filtering, and cleans up.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the path for the generated barcode image
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // Generate a Code128 barcode and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "AsposeSample"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image file was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode using minimal XDimension settings to filter sub‑pixel noise
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            // Activate UseMinimalXDimension mode and set MinimalXDimension to 1 pixel
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 1f;

            // Perform recognition
            BarCodeResult[] results = reader.ReadBarCodes();

            Console.WriteLine($"Barcodes read: {results.Length}");
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Clean up temporary files and directory
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program exit
        }
    }
}