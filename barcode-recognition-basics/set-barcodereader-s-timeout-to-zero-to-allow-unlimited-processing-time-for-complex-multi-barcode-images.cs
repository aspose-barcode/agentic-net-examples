// Title: Unlimited Timeout for BarCodeReader with Multi‑Barcode Image
// Description: Demonstrates setting BarCodeReader.Timeout to zero, allowing unlimited processing time when decoding a complex image that contains multiple barcodes.
// Category-Description: This example belongs to the Aspose.BarCode reading and generation category. It showcases how to generate different barcode symbologies, combine them into a single image, and then use BarCodeReader (key API class) to decode all supported types. Developers often need to handle images with many barcodes or high‑resolution scans, where the default timeout may be insufficient; setting Timeout to zero removes this limitation.
// Prompt: Set BarCodeReader's TimeOut to zero to allow unlimited processing time for complex multi‑barcode images.
// Tags: barcode, barcode generation, barcode reading, timeout, unlimited, aspose.barcode, multi-barcode, png

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates two different barcodes, combines them into a single image,
/// and reads all barcodes using an unlimited timeout setting.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary files, generates barcodes,
    /// combines them, reads them with unlimited timeout, and cleans up resources.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Paths for the generated barcode images and the combined image
        string barcodePath1 = Path.Combine(tempFolder, "code1.png");
        string barcodePath2 = Path.Combine(tempFolder, "code2.png");
        string combinedPath = Path.Combine(tempFolder, "combined.png");

        // Generate first barcode (Code128) and save as PNG
        using (var generator1 = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator1.Save(barcodePath1, BarCodeImageFormat.Png);
        }

        // Generate second barcode (QR) and save as PNG
        using (var generator2 = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            generator2.Save(barcodePath2, BarCodeImageFormat.Png);
        }

        // Load the two barcode images and combine them side by side
        using (var img1 = (Bitmap)Image.FromFile(barcodePath1))
        using (var img2 = (Bitmap)Image.FromFile(barcodePath2))
        {
            // Calculate combined dimensions with a small margin
            int combinedWidth = img1.Width + img2.Width + 20; // extra spacing
            int combinedHeight = Math.Max(img1.Height, img2.Height) + 20;

            using (var combinedBitmap = new Bitmap(combinedWidth, combinedHeight))
            {
                using (var graphics = Graphics.FromImage(combinedBitmap))
                {
                    // Fill background with white
                    graphics.Clear(Aspose.Drawing.Color.White);
                    // Draw first barcode
                    graphics.DrawImage(img1, 10, 10, img1.Width, img1.Height);
                    // Draw second barcode next to the first one
                    graphics.DrawImage(img2, img1.Width + 20, 10, img2.Width, img2.Height);
                }

                // Save the combined image to disk
                combinedBitmap.Save(combinedPath, ImageFormat.Png);
            }
        }

        // Read barcodes from the combined image with unlimited timeout
        using (var reader = new BarCodeReader(combinedPath, DecodeType.AllSupportedTypes))
        {
            // Setting Timeout to zero disables the time limit for processing
            reader.Timeout = 0;

            // Retrieve all detected barcodes
            BarCodeResult[] results = reader.ReadBarCodes();

            Console.WriteLine($"Barcodes found: {results.Length}");
            foreach (var result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Clean up temporary files (optional)
        try
        {
            File.Delete(barcodePath1);
            File.Delete(barcodePath2);
            File.Delete(combinedPath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignore any cleanup errors
        }
    }
}