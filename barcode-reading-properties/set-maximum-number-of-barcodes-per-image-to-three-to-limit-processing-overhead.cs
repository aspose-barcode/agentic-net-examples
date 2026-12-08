// Title: Limit Barcode Reading to Maximum Three per Image
// Description: Demonstrates generating multiple Code128 barcodes, combining them into a single image, and reading up to three barcodes from the combined image to reduce processing overhead.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, Bitmap and Graphics for image composition, and BarCodeReader for decoding. Typical scenarios include batch barcode creation, image stitching, and controlled barcode extraction where developers need to limit the number of decoded symbols to improve performance.
// Prompt: Set maximum number of barcodes per image to three to limit processing overhead.
// Tags: code128, barcode generation, barcode recognition, limit results, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates several Code128 barcodes, merges them into one image,
/// and reads a maximum of three barcodes from the combined image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates barcodes, combines them, reads up to three barcodes,
    /// and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a temporary working directory for all generated files
        string workDir = Path.Combine(Path.GetTempPath(), "BarCodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Generate individual barcode images
        const int barcodeCount = 5;
        string[] barcodeFiles = new string[barcodeCount];
        for (int i = 0; i < barcodeCount; i++)
        {
            string text = $"Code{i + 1}";
            string filePath = Path.Combine(workDir, $"barcode_{i + 1}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, text))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodeFiles[i] = filePath;
        }

        // Combine the generated barcodes into a single horizontal image
        int singleWidth = 120;
        int singleHeight = 80;
        int canvasWidth = singleWidth * barcodeCount;
        int canvasHeight = singleHeight;
        string combinedPath = Path.Combine(workDir, "combined.png");
        using (var canvas = new Bitmap(canvasWidth, canvasHeight))
        {
            using (var graphics = Graphics.FromImage(canvas))
            {
                graphics.Clear(Color.White);
                for (int i = 0; i < barcodeCount; i++)
                {
                    using (var bmp = new Bitmap(barcodeFiles[i]))
                    {
                        int x = i * singleWidth;
                        graphics.DrawImage(bmp, x, 0, singleWidth, singleHeight);
                    }
                }
            }
            canvas.Save(combinedPath, ImageFormat.Png);
        }

        // Verify that the combined image was successfully created
        if (!File.Exists(combinedPath))
        {
            Console.WriteLine("Combined image was not created.");
            return;
        }

        // Read barcodes from the combined image, limiting the processing to three results
        using (var reader = new BarCodeReader(combinedPath, DecodeType.Code128))
        {
            BarCodeResult[] results = reader.ReadBarCodes();
            int maxToProcess = 3;
            int processed = 0;
            foreach (BarCodeResult result in results)
            {
                if (processed >= maxToProcess)
                    break;

                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                processed++;
            }
            Console.WriteLine($"Total barcodes found: {reader.FoundCount}. Processed: {processed} (max 3).");
        }

        // Cleanup temporary files and directories
        try
        {
            foreach (var file in barcodeFiles)
                File.Delete(file);
            File.Delete(combinedPath);
            Directory.Delete(workDir);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program outcome
        }
    }
}