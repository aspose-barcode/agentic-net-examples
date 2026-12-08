// Title: Demonstrate AllowIncorrectBarcodes setting for barcode debugging
// Description: Shows how to enable QualitySettings.AllowIncorrectBarcodes to read potentially corrupted Code128 barcodes during debugging.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader, QualitySettings, and DecodeType classes. Developers often need to handle imperfect scans or damaged images; enabling AllowIncorrectBarcodes helps capture barcodes that would otherwise be rejected. Ideal for debugging and testing scenarios where barcode integrity is uncertain.
// Prompt: Enable QualitySettings.AllowIncorrectBarcodes to capture potentially unreadable barcodes during debugging sessions.
// Tags: barcode, debugging, allowincorrectbarcodes, code128, generation, recognition, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode, intentionally corrupts it,
/// and demonstrates the effect of the QualitySettings.AllowIncorrectBarcodes flag
/// when reading the damaged image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates temporary files, generates and corrupts a barcode,
    /// reads it with and without allowing incorrect barcodes, and cleans up resources.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the example files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDebug_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the original and corrupted barcode images
        string originalPath = Path.Combine(tempFolder, "original.png");
        string corruptedPath = Path.Combine(tempFolder, "corrupted.png");

        // Generate a simple Code128 barcode and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456789"))
        {
            generator.Save(originalPath, BarCodeImageFormat.Png);
        }

        // Corrupt the barcode by drawing a diagonal black line across the image
        using (var bitmap = new Bitmap(originalPath))
        {
            using (var graphics = Graphics.FromImage(bitmap))
            {
                using (var pen = new Pen(Aspose.Drawing.Color.Black, 5f))
                {
                    graphics.DrawLine(pen, 0, 0, bitmap.Width, bitmap.Height);
                }
            }
            bitmap.Save(corruptedPath, Aspose.Drawing.Imaging.ImageFormat.Png);
        }

        // Local function that reads barcodes from an image using a specific AllowIncorrectBarcodes setting
        void ReadBarcodes(string imagePath, bool allowIncorrect)
        {
            Console.WriteLine($"Reading \"{Path.GetFileName(imagePath)}\" with AllowIncorrectBarcodes = {allowIncorrect}");
            using (var reader = new BarCodeReader(imagePath, DecodeType.Code128))
            {
                // Apply the requested quality setting before reading
                reader.QualitySettings.AllowIncorrectBarcodes = allowIncorrect;

                // Perform the read operation
                BarCodeResult[] results = reader.ReadBarCodes();
                Console.WriteLine($"Barcodes read: {results.Length}");

                // Output each found barcode's type and text
                foreach (BarCodeResult result in reader.FoundBarCodes)
                {
                    Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                }
                Console.WriteLine();
            }
        }

        // Attempt to read the corrupted image without allowing incorrect barcodes
        ReadBarcodes(corruptedPath, false);

        // Attempt to read the same image while allowing incorrect barcodes
        ReadBarcodes(corruptedPath, true);

        // Clean up temporary files and directory; ignore any errors during cleanup
        try
        {
            File.Delete(originalPath);
            File.Delete(corruptedPath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program exit
        }
    }
}