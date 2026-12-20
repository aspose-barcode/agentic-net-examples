// Title: Create a cross layout of multiple barcodes and export as GIF
// Description: Generates five barcode types (QR Code, EAN13, Code 128, MSI, and Postnet) arranged in a cross pattern on a bitmap canvas and saves the composition as a GIF image.
// Category-Description: This example demonstrates Aspose.BarCode barcode generation combined with Aspose.Drawing bitmap composition. It shows how to create individual barcodes, render them to PNG streams, and place them on a single canvas using Graphics. Typical use cases include creating composite images for shipping labels, marketing materials, or UI previews where multiple symbologies need to be displayed together.
// Prompt: Produce a canvas containing five barcodes—QR Code, EAN, Code 128, MSI, and postal—arranged in a cross and export as GIF. Use a compatible local bitmap-composition backend.
// Tags: barcode, generation, qr, ean13, code128, msi, postnet, gif, cross layout, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to generate several barcodes, arrange them in a cross layout on a bitmap canvas,
/// and save the final composition as a GIF image using Aspose.BarCode and Aspose.Drawing.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode images, composes them on a canvas, and writes the result to disk.
    /// </summary>
    static void Main()
    {
        // Define output file path and canvas dimensions
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "BarcodesCross.gif");
        int canvasWidth = 800;
        int canvasHeight = 800;

        // Create a blank bitmap that will serve as the canvas
        using (var canvas = new Bitmap(canvasWidth, canvasHeight))
        {
            // Obtain a Graphics object for drawing on the canvas
            using (var graphics = Graphics.FromImage(canvas))
            {
                // Fill the background with white
                graphics.Clear(Color.White);

                // Define the barcode specifications (type and data)
                var barcodes = new[]
                {
                    new { Type = EncodeTypes.QR, Text = "https://example.com" },
                    new { Type = EncodeTypes.EAN13, Text = "1234567890128" },
                    new { Type = EncodeTypes.Code128, Text = "CODE128" },
                    new { Type = EncodeTypes.MSI, Text = "123456" },
                    new { Type = EncodeTypes.Postnet, Text = "12345678" }
                };

                // Array to hold generated bitmap images for each barcode
                var bitmaps = new Bitmap[barcodes.Length];

                // Generate each barcode, render it to a PNG stream, and load it into a Bitmap
                for (int i = 0; i < barcodes.Length; i++)
                {
                    using (var generator = new BarcodeGenerator(barcodes[i].Type, barcodes[i].Text))
                    {
                        // Set a reasonable module size for visibility
                        generator.Parameters.Barcode.XDimension.Point = 2f;

                        using (var ms = new MemoryStream())
                        {
                            // Save the barcode as PNG into the memory stream
                            generator.Save(ms, BarCodeImageFormat.Png);
                            ms.Position = 0;

                            // Load the PNG data into a Bitmap object
                            bitmaps[i] = new Bitmap(ms);
                        }
                    }
                }

                // Index of the barcode that will be placed at the center of the canvas
                int centerIdx = 2; // Code128 at center

                // Position each bitmap on the canvas according to the cross layout
                for (int i = 0; i < bitmaps.Length; i++)
                {
                    var bmp = bitmaps[i];
                    int x = 0, y = 0;

                    if (i == centerIdx)
                    {
                        // Center position
                        x = (canvasWidth - bmp.Width) / 2;
                        y = (canvasHeight - bmp.Height) / 2;
                    }
                    else if (i == 0) // Top (QR)
                    {
                        x = (canvasWidth - bmp.Width) / 2;
                        y = 0;
                    }
                    else if (i == 4) // Bottom (Postnet)
                    {
                        x = (canvasWidth - bmp.Width) / 2;
                        y = canvasHeight - bmp.Height;
                    }
                    else if (i == 1) // Left (EAN13)
                    {
                        x = 0;
                        y = (canvasHeight - bmp.Height) / 2;
                    }
                    else if (i == 3) // Right (MSI)
                    {
                        x = canvasWidth - bmp.Width;
                        y = (canvasHeight - bmp.Height) / 2;
                    }

                    // Draw the barcode bitmap onto the canvas
                    graphics.DrawImage(bmp, x, y, bmp.Width, bmp.Height);

                    // Release the bitmap resources now that it has been drawn
                    bmp.Dispose();
                }
            }

            // Save the composed canvas as a GIF file
            canvas.Save(outputPath, ImageFormat.Gif);
        }

        Console.WriteLine($"Barcode cross image saved to: {outputPath}");
    }
}