// Title: Detect QR Barcode in Gaussian‑Noisy Image Using MinimalXDimension Filtering
// Description: This example generates a QR barcode, adds Gaussian noise to the image, and then reads the barcode using Aspose.BarCode with MinimalXDimension filtering to improve detection.
// Category-Description: Demonstrates Aspose.BarCode image preprocessing and high‑quality barcode recognition. It covers barcode generation (BarcodeGenerator), image manipulation (Aspose.Drawing), and advanced reading settings (BarCodeReader.QualitySettings) such as XDimensionMode, MinimalXDimension, and deconvolution. Useful for developers needing robust detection of barcodes in noisy or low‑resolution images.
// Prompt: Test barcode detection on images with added Gaussian noise while using MinimalXDimension filtering.
// Tags: qr,barcode,generation,recognition,gaussian noise,filtering,minimalxdimension,aspose.barcode,aspose.drawing,csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a QR barcode, adding Gaussian noise, and detecting it with
/// MinimalXDimension filtering using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a noisy QR barcode image, reads it,
    /// and outputs detection results to the console.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary folder for intermediate files
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeNoiseTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // --------------------------------------------------------------------
        // Generate a QR barcode and save it as a PNG image in memory
        // --------------------------------------------------------------------
        string codeText = "Test123";
        string barcodePath = Path.Combine(tempFolder, "barcode.png");
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Set a small XDimension for clearer visual effect when noise is added
            generator.Parameters.Barcode.XDimension.Point = 2f;

            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0;

                // Load the generated image into a bitmap for pixel manipulation
                using (var bitmap = new Bitmap(ms))
                {
                    // Add Gaussian noise with a standard deviation of 20.0
                    AddGaussianNoise(bitmap, 20.0);

                    // Save the noisy image to the temporary file system
                    using (var outStream = new FileStream(barcodePath, FileMode.Create, FileAccess.Write))
                    {
                        bitmap.Save(outStream, ImageFormat.Png);
                    }
                }
            }
        }

        // --------------------------------------------------------------------
        // Read the noisy barcode using MinimalXDimension filtering and high quality settings
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            // Configure quality settings to improve detection in noisy images
            reader.QualitySettings.XDimension = XDimensionMode.UseMinimalXDimension;
            reader.QualitySettings.MinimalXDimension = 2f;
            reader.QualitySettings.BarcodeQuality = BarcodeQualityMode.High;
            reader.QualitySettings.Deconvolution = DeconvolutionMode.Fast;

            // Perform barcode detection
            var results = reader.ReadBarCodes();
            Console.WriteLine($"Detected {results.Length} barcode(s) in noisy image.");

            // Output details of each detected barcode
            foreach (var result in results)
            {
                Console.WriteLine($"CodeText: {result.CodeText}");
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"ReadingQuality: {result.ReadingQuality}");
            }
        }

        // --------------------------------------------------------------------
        // Clean up temporary files and directories
        // --------------------------------------------------------------------
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore any cleanup errors to avoid breaking the example flow
        }
    }

    /// <summary>
    /// Adds Gaussian noise to each pixel of the provided bitmap.
    /// </summary>
    /// <param name="bitmap">The bitmap to modify.</param>
    /// <param name="sigma">Standard deviation of the Gaussian distribution.</param>
    static void AddGaussianNoise(Bitmap bitmap, double sigma)
    {
        int width = bitmap.Width;
        int height = bitmap.Height;
        var rand = new Random();

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var original = bitmap.GetPixel(x, y);
                double noiseR = GaussianRandom(rand, sigma);
                double noiseG = GaussianRandom(rand, sigma);
                double noiseB = GaussianRandom(rand, sigma);

                int r = Clamp(original.R + (int)Math.Round(noiseR), 0, 255);
                int g = Clamp(original.G + (int)Math.Round(noiseG), 0, 255);
                int b = Clamp(original.B + (int)Math.Round(noiseB), 0, 255);

                var noisyColor = Aspose.Drawing.Color.FromArgb(r, g, b);
                bitmap.SetPixel(x, y, noisyColor);
            }
        }
    }

    /// <summary>
    /// Generates a random value following a Gaussian (normal) distribution using the Box‑Muller transform.
    /// </summary>
    /// <param name="rand">Random number generator.</param>
    /// <param name="sigma">Standard deviation of the distribution.</param>
    /// <returns>A double representing Gaussian‑distributed noise.</returns>
    static double GaussianRandom(Random rand, double sigma)
    {
        // Box-Muller transform
        double u1 = 1.0 - rand.NextDouble(); // avoid log(0)
        double u2 = 1.0 - rand.NextDouble();
        double randStdNormal = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2);
        return sigma * randStdNormal;
    }

    /// <summary>
    /// Clamps an integer value between a minimum and maximum inclusive range.
    /// </summary>
    /// <param name="value">The value to clamp.</param>
    /// <param name="min">Minimum allowed value.</param>
    /// <param name="max">Maximum allowed value.</param>
    /// <returns>The clamped integer.</returns>
    static int Clamp(int value, int min, int max)
    {
        if (value < min) return min;
        if (value > max) return max;
        return value;
    }
}