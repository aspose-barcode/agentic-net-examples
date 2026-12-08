// Title: Adjust DPI Settings for Accurate Barcode Detection
// Description: Demonstrates how to set image DPI when loading a bitmap to improve barcode region detection using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode image processing and barcode recognition category. It shows how to generate a barcode image, modify its resolution (DPI) before recognition, and read the barcode using BarCodeReader. Developers working with barcode scanning from scanned images often need to adjust DPI to ensure reliable detection, especially when dealing with low‑resolution sources.
// Prompt: Adjust DPI settings when loading images to ensure accurate barcode region detection.
// Tags: barcode, dpi, resolution, barcode generation, barcode recognition, code128, aspose.barcode, image processing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates adjusting DPI of a loaded image to improve barcode detection using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the sample. Generates a barcode, changes its DPI, reads it, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "DpiSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the path for the generated barcode image
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // Generate a simple Code128 barcode image
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set a higher resolution for generation to produce a clearer image
            generator.Parameters.Resolution = 300;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify the file exists before attempting to read it
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found: " + barcodePath);
            return;
        }

        // Load the image, adjust its DPI, and read barcodes
        using (var bitmap = new Bitmap(barcodePath))
        {
            // Adjust DPI to improve detection accuracy
            bitmap.SetResolution(300f, 300f);

            // Initialize the barcode reader for all supported types
            using (var reader = new BarCodeReader(bitmap, DecodeType.AllSupportedTypes))
            {
                bool anyFound = false;

                // Iterate through detected barcodes
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    anyFound = true;
                    Console.WriteLine($"Detected [{result.CodeTypeName}]: {result.CodeText}");
                }

                if (!anyFound)
                {
                    Console.WriteLine("No barcodes detected.");
                }
            }
        }

        // Clean up temporary files
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program outcome
        }
    }
}