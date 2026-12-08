// Title: Effect of Deconvolution Mode on Low‑Contrast Barcode Recognition
// Description: Demonstrates how disabling deconvolution (Fast mode) versus enabling it (Slow mode) impacts the recognition of a low‑contrast Code128 barcode. The example generates a barcode with similar foreground/background colors and compares detection counts.
// Category-Description: This example belongs to the Aspose.BarCode recognition category, illustrating the use of BarCodeReader, QualitySettings, and DeconvolutionMode to tune image preprocessing. Developers working with low‑contrast or noisy barcodes often adjust deconvolution to improve accuracy, and this snippet shows typical API usage for evaluating such settings. Suitable for search queries about barcode deconvolution impact.
// Prompt: Evaluate the effect of disabling deconvolution on recognition accuracy for low‑contrast barcodes.
// Tags: code128, low-contrast, deconvolution, recognition, qualitysettings, aspose.barcode, barcodegeneration, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates the impact of deconvolution settings on recognizing low‑contrast barcodes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a low‑contrast barcode, reads it with different deconvolution modes,
    /// and outputs the number of recognized barcodes for each mode.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // Generate a low‑contrast Code128 barcode image in memory
        // ------------------------------------------------------------
        byte[] barcodeBytes;
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Use similar gray values for foreground and background to simulate low contrast
            generator.Parameters.Barcode.BarColor = Color.FromArgb(100, 100, 100);
            generator.Parameters.BackColor = Color.FromArgb(120, 120, 120);

            // Save the barcode to a memory stream as PNG and capture the byte array
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                barcodeBytes = ms.ToArray();
            }
        }

        // ------------------------------------------------------------
        // Recognize the barcode with deconvolution disabled (Fast mode)
        // ------------------------------------------------------------
        int countFast = ReadBarcode(barcodeBytes, DeconvolutionMode.Fast);

        // ------------------------------------------------------------
        // Recognize the barcode with deconvolution enabled (Slow mode)
        // ------------------------------------------------------------
        int countSlow = ReadBarcode(barcodeBytes, DeconvolutionMode.Slow);

        // Output the results for comparison
        Console.WriteLine($"Deconvolution Fast (minimal processing): recognized {countFast} barcode(s).");
        Console.WriteLine($"Deconvolution Slow (heavy processing):   recognized {countSlow} barcode(s).");
    }

    /// <summary>
    /// Reads barcodes from an image byte array using the specified deconvolution mode.
    /// </summary>
    /// <param name="imageData">The image data containing the barcode.</param>
    /// <param name="mode">The deconvolution mode to apply (Fast or Slow).</param>
    /// <returns>The number of barcodes detected.</returns>
    static int ReadBarcode(byte[] imageData, DeconvolutionMode mode)
    {
        // Load the image from the byte array into a memory stream
        using (var stream = new MemoryStream(imageData))
        {
            // Initialize the reader for Code128 symbology
            using (var reader = new BarCodeReader(stream, DecodeType.Code128))
            {
                // Apply the requested deconvolution setting
                reader.QualitySettings.Deconvolution = mode;

                // Perform recognition and return the count of results
                BarCodeResult[] results = reader.ReadBarCodes();
                return results.Length;
            }
        }
    }
}