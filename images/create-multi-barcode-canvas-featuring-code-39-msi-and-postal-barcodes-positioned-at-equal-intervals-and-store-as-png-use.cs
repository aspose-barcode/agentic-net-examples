// Title: Create a multi‑barcode canvas with Code 39, MSI, and Postnet and save as PNG
// Description: Generates three different barcodes (Code 39, MSI, and Postnet), composes them onto a single bitmap canvas with equal spacing, and saves the result as a PNG file.
// Category-Description: This example belongs to the barcode generation and image composition category of Aspose.BarCode. It demonstrates using BarcodeGenerator to create individual barcode images, combining them on a bitmap using Aspose.Drawing, and exporting the final image. Developers often need to generate multiple barcodes and merge them into a single document for printing labels, receipts, or packaging.
// Prompt: Create a multi‑barcode canvas featuring Code 39, MSI, and postal barcodes positioned at equal intervals and store as PNG. Use a compatible local bitmap-composition backend.
// Tags: barcode generation, code39, msi, postnet, png, canvas, aspose.barcode, aspose.drawing

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating multiple barcodes, arranging them on a single canvas, and saving the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates Code 39, MSI, and Postnet barcodes, draws them on a bitmap canvas with equal spacing, and writes the canvas to a PNG file.
    /// </summary>
    static void Main()
    {
        // Prepare a list to hold barcode generators for each symbology.
        var generators = new List<BarcodeGenerator>();

        // ----- Code 39 barcode -----
        var genCode39 = new BarcodeGenerator(EncodeTypes.Code39);
        genCode39.SetCodeText("CODE39", Encoding.UTF8);
        generators.Add(genCode39);

        // ----- MSI barcode -----
        var genMsi = new BarcodeGenerator(EncodeTypes.MSI);
        genMsi.SetCodeText("123456", Encoding.UTF8);
        generators.Add(genMsi);

        // ----- Postal (Postnet) barcode -----
        var genPostal = new BarcodeGenerator(EncodeTypes.Postnet);
        genPostal.SetCodeText("12345", Encoding.UTF8);
        generators.Add(genPostal);

        // Generate individual barcode images and store them in a list.
        var barcodeImages = new List<Bitmap>();
        foreach (var gen in generators)
        {
            Bitmap bmp = gen.GenerateBarCodeImage();
            barcodeImages.Add(bmp);
        }

        // Determine the required canvas size based on the widest barcode and total height plus spacing.
        int maxWidth = 0;
        int totalHeight = 0;
        int spacing = 20; // Pixels between barcodes.

        foreach (var img in barcodeImages)
        {
            if (img.Width > maxWidth) maxWidth = img.Width;
            totalHeight += img.Height;
        }
        totalHeight += spacing * (barcodeImages.Count - 1);

        // Create a blank canvas and draw each barcode image onto it at the calculated positions.
        using (var canvas = new Bitmap(maxWidth, totalHeight))
        {
            using (var graphics = Graphics.FromImage(canvas))
            {
                graphics.Clear(Color.White);
                int yOffset = 0;
                foreach (var img in barcodeImages)
                {
                    graphics.DrawImage(img, 0, yOffset);
                    yOffset += img.Height + spacing;
                }
            }

            // Save the composed canvas as a PNG file in the current directory.
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "multi_barcode.png");
            canvas.Save(outputPath, ImageFormat.Png);
            Console.WriteLine($"Multi-barcode image saved to: {outputPath}");
        }

        // Release resources held by individual barcode images.
        foreach (var img in barcodeImages)
        {
            img.Dispose();
        }
    }
}