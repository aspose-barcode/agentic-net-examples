// Title: Composite BMP Image with Postal, QR, and Code 39 Barcodes
// Description: Demonstrates generating three different barcode types, placing them on a bitmap canvas at defined pixel positions, and exporting the result as a BMP file.
// Category-Description: This example belongs to the Aspose.BarCode generation and image composition category. It showcases the use of BarcodeGenerator (EncodeTypes) to create barcode images, Aspose.Drawing.Bitmap for bitmap handling, and Graphics for drawing. Typical scenarios include creating composite labels, tickets, or marketing materials where multiple barcodes must appear together. Developers often need to combine barcodes with custom graphics before saving to common image formats.
// Prompt: Compose a picture with postal, QR Code, and Code 39 barcodes at specific pixel coordinates and export BMP. Use a compatible local bitmap-composition backend.
// Tags: barcode, generation, composite, bmp, postal, qr, code39, aspose.barcode, bitmap, graphics

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates individual barcodes, composes them onto a single bitmap canvas,
/// and saves the result as a BMP image file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates three barcodes, draws them on a canvas,
    /// and writes the composite image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the composite BMP image.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CompositeBarcodes.bmp");

        // Initialize barcode generators for Postal, QR, and Code 39 symbologies.
        using (var postalGen = new BarcodeGenerator(EncodeTypes.Postnet, "123456789"))
        using (var qrGen = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        using (var code39Gen = new BarcodeGenerator(EncodeTypes.Code39, "CODE39"))
        {
            // Generate bitmap images for each barcode.
            using (Bitmap postalBmp = postalGen.GenerateBarCodeImage())
            using (Bitmap qrBmp = qrGen.GenerateBarCodeImage())
            using (Bitmap code39Bmp = code39Gen.GenerateBarCodeImage())
            {
                // Set canvas dimensions (adjust width/height as needed for your layout).
                int canvasWidth = 800;
                int canvasHeight = 600;

                // Create a blank canvas with a 24‑bit RGB pixel format.
                using (Bitmap canvas = new Bitmap(canvasWidth, canvasHeight, PixelFormat.Format24bppRgb))
                {
                    // Obtain a Graphics object to draw on the canvas.
                    using (Graphics graphics = Graphics.FromImage(canvas))
                    {
                        // Fill the background with white color.
                        graphics.Clear(Color.White);

                        // Draw each barcode at its designated pixel coordinates.
                        graphics.DrawImage(postalBmp, 50, 50);      // Postal barcode at (50, 50)
                        graphics.DrawImage(qrBmp, 300, 50);        // QR Code at (300, 50)
                        graphics.DrawImage(code39Bmp, 50, 300);    // Code 39 barcode at (50, 300)
                    }

                    // Save the composed image as a BMP file.
                    canvas.Save(outputPath, ImageFormat.Bmp);
                }
            }
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Composite barcode image saved to: {outputPath}");
    }
}