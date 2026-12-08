// Title: Compare barcode detection with and without UseMinimalXDimension on noisy images
// Description: Demonstrates generating multiple Code128 barcodes, combining them into a single image, adding random noise, and comparing the number of barcodes detected when the XDimension setting is left at default versus when UseMinimalXDimension is enabled.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, illustrating how to configure XDimension quality settings for barcode detection in noisy images. It uses BarCodeGenerator for creating barcodes, Bitmap/Graphics for image composition, and BarCodeReader with QualitySettings to adjust XDimension. Developers often need to fine‑tune detection parameters to improve accuracy on low‑quality or noisy scans.
// Prompt: Compare the number of detected barcodes when UseMinimalXDimension is toggled on versus off for noisy images.
// Tags: code128, barcode detection, useminimalxdimension, noisy image, qualitysettings, aspnet.barcode, barcodereader, barcodegenerator

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates the effect of the UseMinimalXDimension setting on barcode detection in noisy images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates barcodes, creates a noisy composite image, and compares detection counts with different XDimension settings.
    /// </summary>
    static void Main()
    {
        // Create a temporary working folder for all generated files
        string workFolder = Path.Combine(Path.GetTempPath(), "BarcodeXDimDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Generate sample Code128 barcodes and store their file paths
        List<string> barcodePaths = new List<string>();
        string[] texts = { "ABC123", "DEF456", "GHI789" };
        for (int i = 0; i < texts.Length; i++)
        {
            string filePath = Path.Combine(workFolder, $"barcode_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, texts[i]))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            barcodePaths.Add(filePath);
        }

        // Determine the size needed for a composite image that contains all barcodes side by side
        int totalWidth = 0;
        int maxHeight = 0;
        foreach (var path in barcodePaths)
        {
            using (var bmp = new Bitmap(path))
            {
                totalWidth += bmp.Width + 10; // Add spacing between barcodes
                if (bmp.Height > maxHeight) maxHeight = bmp.Height;
            }
        }

        // Create the composite image and draw each barcode onto it
        string compositePath = Path.Combine(workFolder, "composite.png");
        using (var composite = new Bitmap(totalWidth, maxHeight + 20))
        {
            using (var graphics = Graphics.FromImage(composite))
            {
                graphics.Clear(Color.White);
                int offsetX = 5;
                foreach (var path in barcodePaths)
                {
                    using (var bmp = new Bitmap(path))
                    {
                        graphics.DrawImage(bmp, offsetX, 10, bmp.Width, bmp.Height);
                        offsetX += bmp.Width + 10;
                    }
                }
            }
            composite.Save(compositePath, ImageFormat.Png);
        }

        // Add random noise (~5% of total pixels) to the composite image to simulate a low‑quality scan
        string noisyPath = Path.Combine(workFolder, "noisy.png");
        using (var noisyBmp = new Bitmap(compositePath))
        {
            Random rnd = new Random();
            int noisePixels = (noisyBmp.Width * noisyBmp.Height) / 20;
            for (int n = 0; n < noisePixels; n++)
            {
                int x = rnd.Next(noisyBmp.Width);
                int y = rnd.Next(noisyBmp.Height);
                Color noiseColor = Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));
                noisyBmp.SetPixel(x, y, noiseColor);
            }
            noisyBmp.Save(noisyPath, ImageFormat.Png);
        }

        // Read barcodes using the default XDimension (normal mode)
        int countNormal = 0;
        using (var reader = new BarCodeReader(noisyPath, DecodeType.Code128))
        {
            var results = reader.ReadBarCodes();
            countNormal = results.Length;
        }

        // Read barcodes with UseMinimalXDimension mode enabled
        int countMinimal = 0;
        using (var reader = new BarCodeReader(noisyPath, DecodeType.Code128))
        {
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 1f;
            var results = reader.ReadBarCodes();
            countMinimal = results.Length;
        }

        // Output the comparison of detection counts
        Console.WriteLine($"Barcodes detected with default XDimension: {countNormal}");
        Console.WriteLine($"Barcodes detected with UseMinimalXDimension: {countMinimal}");

        // Cleanup temporary files and folder (optional)
        try
        {
            Directory.Delete(workFolder, true);
        }
        catch
        {
            // Ignore any errors during cleanup
        }
    }
}