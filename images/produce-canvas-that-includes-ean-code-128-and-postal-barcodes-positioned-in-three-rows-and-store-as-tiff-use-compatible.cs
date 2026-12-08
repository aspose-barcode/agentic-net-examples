// Title: Combine EAN, Code 128, and Postal barcodes on a single TIFF canvas
// Description: Demonstrates generating three different barcode types, arranging them in rows on a bitmap canvas, and saving the result as a TIFF image.
// Category-Description: This example belongs to the Aspose.BarCode image composition category, showcasing how to use BarcodeGenerator, Bitmap, and Graphics classes to create and combine multiple barcodes. Typical use cases include batch label creation, multi‑symbology documents, and printable composite images. Developers often need to generate individual barcodes, align them, and export to common image formats like TIFF.
// Prompt: Produce a canvas that includes EAN, Code 128, and postal barcodes positioned in three rows and store as TIFF. Use a compatible local bitmap-composition backend.
// Tags: ean, code128, postal, barcode generation, tiff, canvas, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates EAN‑13, Code 128, and POSTNET barcodes, composes them on a single bitmap canvas,
/// and saves the combined image as a TIFF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates individual barcode images, draws them onto a canvas,
    /// and writes the result to disk.
    /// </summary>
    static void Main()
    {
        // Prepare three barcode generators, one for each symbology
        using (var eanGen = new BarcodeGenerator(EncodeTypes.EAN13, "1234567890128"))
        {
            eanGen.Parameters.Barcode.XDimension.Point = 2f;

            using (var code128Gen = new BarcodeGenerator(EncodeTypes.Code128, "ABC123"))
            {
                code128Gen.Parameters.Barcode.XDimension.Point = 2f;

                using (var postalGen = new BarcodeGenerator(EncodeTypes.Postnet, "12345"))
                {
                    postalGen.Parameters.Barcode.XDimension.Point = 2f;

                    // Generate individual barcode images as Bitmaps
                    using (Bitmap eanBmp = eanGen.GenerateBarCodeImage())
                    using (Bitmap code128Bmp = code128Gen.GenerateBarCodeImage())
                    using (Bitmap postalBmp = postalGen.GenerateBarCodeImage())
                    {
                        // Determine the canvas size based on the widest barcode and total height plus spacing
                        int canvasWidth = Math.Max(eanBmp.Width, Math.Max(code128Bmp.Width, postalBmp.Width));
                        int spacing = 10; // pixels between rows
                        int canvasHeight = eanBmp.Height + code128Bmp.Height + postalBmp.Height + spacing * 2;

                        // Create a blank canvas bitmap with a white background
                        using (Bitmap canvas = new Bitmap(canvasWidth, canvasHeight))
                        {
                            using (Graphics g = Graphics.FromImage(canvas))
                            {
                                g.Clear(Color.White);

                                int y = 0;

                                // Draw EAN‑13 barcode centered horizontally
                                g.DrawImage(eanBmp, (canvasWidth - eanBmp.Width) / 2, y);
                                y += eanBmp.Height + spacing;

                                // Draw Code 128 barcode centered horizontally
                                g.DrawImage(code128Bmp, (canvasWidth - code128Bmp.Width) / 2, y);
                                y += code128Bmp.Height + spacing;

                                // Draw POSTNET barcode centered horizontally
                                g.DrawImage(postalBmp, (canvasWidth - postalBmp.Width) / 2, y);
                            }

                            // Save the composed canvas as a TIFF file
                            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "combined_barcodes.tif");
                            canvas.Save(outputPath, ImageFormat.Tiff);
                            Console.WriteLine($"Combined barcode image saved to: {outputPath}");
                        }
                    }
                }
            }
        }
    }
}