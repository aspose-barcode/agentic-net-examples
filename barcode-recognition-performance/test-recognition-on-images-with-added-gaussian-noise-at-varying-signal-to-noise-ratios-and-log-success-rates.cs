// Title: Barcode recognition under Gaussian noise
// Description: Demonstrates generating a Code128 barcode, adding Gaussian noise at different levels, and measuring recognition success rates.
// Category-Description: This example belongs to the Aspose.BarCode image preprocessing and recognition category. It shows how to use BarcodeGenerator to create barcodes, manipulate bitmap images with Aspose.Drawing, and employ BarCodeReader with quality settings to recognize barcodes in degraded images. Developers often need to test robustness of barcode scanning under noisy conditions, adjust quality settings, and log performance metrics.
// Prompt: Test recognition on images with added Gaussian noise at varying signal‑to‑noise ratios and log success rates.
// Tags: barcode, code128, gaussian noise, recognition, quality settings, aspose.barcode, aspose.drawing, image processing

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates barcode generation, addition of Gaussian noise, and recognition success rate measurement.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a barcode, applies noise levels, and logs recognition success percentages.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary working folder for any intermediate files (not used directly here but kept for consistency)
        string workFolder = Path.Combine(Path.GetTempPath(), "BarcodeNoiseTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Generate the original barcode image (Code128) to be used as a clean reference
        string barcodeText = "Test12345";
        Bitmap originalBitmap;
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, barcodeText))
        {
            originalBitmap = generator.GenerateBarCodeImage();
        }

        // Define a set of Gaussian noise standard deviations to test (higher values = more noise)
        var noiseStdDevs = new List<double> { 5, 10, 20, 30 };
        int attemptsPerLevel = 5; // Number of noisy samples per noise level
        var random = new Random();

        // Header for console output
        Console.WriteLine("NoiseStdDev\tSuccessRate(%)");

        // Iterate over each noise level
        foreach (double stdDev in noiseStdDevs)
        {
            int successCount = 0;

            // Perform multiple attempts for statistical relevance
            for (int attempt = 0; attempt < attemptsPerLevel; attempt++)
            {
                // Create a noisy copy of the original bitmap
                Bitmap noisyBitmap;
                using (var tempBmp = new Bitmap(originalBitmap.Width, originalBitmap.Height, originalBitmap.PixelFormat))
                {
                    // Copy original image into temporary bitmap
                    using (var g = Graphics.FromImage(tempBmp))
                    {
                        g.DrawImage(originalBitmap, 0, 0, originalBitmap.Width, originalBitmap.Height);
                    }

                    // Apply Gaussian noise pixel by pixel
                    for (int y = 0; y < tempBmp.Height; y++)
                    {
                        for (int x = 0; x < tempBmp.Width; x++)
                        {
                            Color origColor = tempBmp.GetPixel(x, y);
                            int r = Clamp(origColor.R + (int)Math.Round(NextGaussian(random, 0, stdDev)));
                            int g = Clamp(origColor.G + (int)Math.Round(NextGaussian(random, 0, stdDev)));
                            int b = Clamp(origColor.B + (int)Math.Round(NextGaussian(random, 0, stdDev)));
                            Color noisyColor = Color.FromArgb(r, g, b);
                            tempBmp.SetPixel(x, y, noisyColor);
                        }
                    }

                    // Clone the noisy bitmap for the reader (reader will dispose it later)
                    noisyBitmap = new Bitmap(tempBmp);
                }

                // Attempt to recognize the barcode from the noisy image
                bool success = false;
                using (var reader = new BarCodeReader(noisyBitmap, DecodeType.AllSupportedTypes))
                {
                    // Adjust quality settings to improve recognition on low‑quality images
                    reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.Low;
                    reader.QualitySettings.Deconvolution = DeconvolutionMode.Fast;
                    reader.QualitySettings.AllowIncorrectBarcodes = true;

                    var results = reader.ReadBarCodes();
                    success = results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText);
                }

                if (success) successCount++;

                // Dispose the noisy bitmap now that recognition is complete
                noisyBitmap.Dispose();
            }

            // Calculate and output the success rate for the current noise level
            double successRate = (double)successCount / attemptsPerLevel * 100.0;
            Console.WriteLine($"{stdDev}\t\t{successRate:F1}");
        }

        // Clean up resources
        originalBitmap.Dispose();
        Directory.Delete(workFolder, true);
    }

    /// <summary>
    /// Ensures a color component stays within the valid byte range (0‑255).
    /// </summary>
    static int Clamp(int value)
    {
        if (value < 0) return 0;
        if (value > 255) return 255;
        return value;
    }

    /// <summary>
    /// Generates a normally distributed random value using the Box‑Muller transform.
    /// </summary>
    /// <param name="rng">Source random number generator.</param>
    /// <param name="mean">Desired mean of the distribution.</param>
    /// <param name="stdDev">Desired standard deviation of the distribution.</param>
    static double NextGaussian(Random rng, double mean = 0, double stdDev = 1)
    {
        // Box-Muller transform
        double u1 = 1.0 - rng.NextDouble();
        double u2 = 1.0 - rng.NextDouble();
        double randStdNormal = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);
        return mean + stdDev * randStdNormal;
    }
}