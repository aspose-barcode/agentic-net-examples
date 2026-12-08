// Title: Generate Swiss Post Parcel International Barcodes and Combine into a TIFF
// Description: Demonstrates how to generate multiple Swiss Post Parcel International barcodes using Aspose.BarCode and merge them into a single multi-page TIFF image.
// Category-Description: This example belongs to the Aspose.BarCode image generation and manipulation category. It showcases the BarcodeGenerator class for creating barcodes, the Aspose.Drawing.Bitmap and Graphics classes for image composition, and saving the result with ImageFormat.Tiff. Developers working with bulk barcode creation, document imaging, or shipping label generation often need to batch‑produce barcodes and combine them into a single file for printing or archival.
// Prompt: Generate a batch of Swiss Post Parcel international barcodes and combine them into a single TIFF image.
// Tags: swisspostparcel, barcode generation, tiff, image composition, aspose.barcode, aspose.drawing

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a batch of Swiss Post Parcel International barcodes
/// and combines them into a single TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates barcodes, composes a TIFF, and saves the result.
    /// </summary>
    static void Main()
    {
        // Prepare output directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);

        // Generate a batch of Swiss Post Parcel International barcodes
        int batchSize = 5;
        List<Bitmap> barcodes = new List<Bitmap>();
        Random rnd = new Random();

        for (int i = 0; i < batchSize; i++)
        {
            // Create a random Swiss Post Parcel International code
            string codeText = GenerateSwissPostInternationalCode(rnd);
            using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, codeText))
            {
                // Set barcode visual parameters
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                generator.Parameters.Barcode.BarHeight.Pixels = 40f;

                // Generate barcode image in memory
                Bitmap bmp = generator.GenerateBarCodeImage();

                // Keep a copy for later drawing
                barcodes.Add(bmp);
                Console.WriteLine($"Generated barcode {i + 1}: {codeText}");
            }
        }

        // Determine combined image size (max width and total height with spacing)
        int spacing = 10;
        int maxWidth = 0;
        int totalHeight = spacing * (batchSize - 1);
        foreach (var bmp in barcodes)
        {
            if (bmp.Width > maxWidth) maxWidth = bmp.Width;
            totalHeight += bmp.Height;
        }

        // Create combined TIFF image
        using (var combined = new Bitmap(maxWidth, totalHeight))
        {
            using (var graphics = Graphics.FromImage(combined))
            {
                // Fill background with white
                graphics.Clear(Color.White);
                int yOffset = 0;

                // Draw each barcode bitmap onto the combined image
                foreach (var bmp in barcodes)
                {
                    graphics.DrawImage(bmp, 0, yOffset);
                    yOffset += bmp.Height + spacing;
                }
            }

            // Save the combined image as a TIFF file
            string combinedPath = Path.Combine(outputDir, "SwissPostParcelBatch.tif");
            combined.Save(combinedPath, ImageFormat.Tiff);
            Console.WriteLine($"Combined TIFF saved to: {combinedPath}");
        }

        // Dispose individual barcode bitmaps to free resources
        foreach (var bmp in barcodes)
        {
            bmp.Dispose();
        }
    }

    /// <summary>
    /// Generates a random Swiss Post Parcel International code.
    /// Format: two uppercase letters, eight digits, and the constant "CH".
    /// </summary>
    /// <param name="rnd">Random number generator.</param>
    /// <returns>Randomly generated code string.</returns>
    static string GenerateSwissPostInternationalCode(Random rnd)
    {
        // Two uppercase letters
        char letter1 = (char)('A' + rnd.Next(26));
        char letter2 = (char)('A' + rnd.Next(26));

        // Eight digits, zero‑padded
        string digits = rnd.Next(0, 100000000).ToString("D8");

        // Append constant "CH"
        return $"{letter1}{letter2}{digits}CH";
    }
}