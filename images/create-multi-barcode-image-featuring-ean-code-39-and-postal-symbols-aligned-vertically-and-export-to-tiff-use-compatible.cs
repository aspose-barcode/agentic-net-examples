// Title: Create a multi‑barcode image with EAN13, Code39, and Postnet and save as TIFF
// Description: Generates three barcodes (EAN‑13, Code 39, and Postnet), stacks them vertically, and exports the combined image to a TIFF file.
// Category-Description: This example demonstrates barcode generation and image composition using Aspose.BarCode. It shows how to generate multiple barcode symbologies, combine them into a single bitmap, and save in a raster format such as TIFF. Developers working with multi‑barcode layouts, custom reports, or shipping labels often need to compose several barcodes into one image using the Aspose.BarCode Generation API and Aspose.Drawing.
// Prompt: Create a multi‑barcode image featuring EAN, Code 39, and postal symbols aligned vertically and export to TIFF. Use a compatible local bitmap-composition backend.
// Tags: barcode generation, ean13, code39, postnet, tiff, image composition, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to generate multiple barcodes, combine them vertically,
/// and save the result as a TIFF image using Aspose.BarCode and Aspose.Drawing.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates EAN‑13, Code 39, and Postnet barcodes,
    /// arranges them on a single canvas, and writes the combined image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MultiBarcode.tiff");

        // Create the first barcode: EAN‑13.
        using (var eanGenerator = new BarcodeGenerator(EncodeTypes.EAN13, "123456789012"))
        {
            eanGenerator.Parameters.Barcode.XDimension.Point = 2f;
            using (Bitmap eanBitmap = eanGenerator.GenerateBarCodeImage())
            {
                // Create the second barcode: Code 39.
                using (var code39Generator = new BarcodeGenerator(EncodeTypes.Code39, "CODE39"))
                {
                    code39Generator.Parameters.Barcode.XDimension.Point = 2f;
                    using (Bitmap code39Bitmap = code39Generator.GenerateBarCodeImage())
                    {
                        // Create the third barcode: Postnet (postal).
                        using (var postnetGenerator = new BarcodeGenerator(EncodeTypes.Postnet, "12345"))
                        {
                            postnetGenerator.Parameters.Barcode.XDimension.Point = 2f;
                            using (Bitmap postnetBitmap = postnetGenerator.GenerateBarCodeImage())
                            {
                                // Calculate the size of the combined image.
                                int spacing = 10; // Space between individual barcodes.
                                int maxWidth = Math.Max(eanBitmap.Width, Math.Max(code39Bitmap.Width, postnetBitmap.Width));
                                int totalHeight = eanBitmap.Height + code39Bitmap.Height + postnetBitmap.Height + spacing * 2;

                                // Create a blank canvas bitmap to hold all barcodes.
                                using (Bitmap canvas = new Bitmap(maxWidth, totalHeight))
                                {
                                    using (Graphics graphics = Graphics.FromImage(canvas))
                                    {
                                        // Fill the canvas background with white.
                                        graphics.Clear(Aspose.Drawing.Color.White);

                                        // Draw each barcode image vertically with spacing.
                                        int yOffset = 0;
                                        graphics.DrawImage(eanBitmap, 0, yOffset);
                                        yOffset += eanBitmap.Height + spacing;
                                        graphics.DrawImage(code39Bitmap, 0, yOffset);
                                        yOffset += code39Bitmap.Height + spacing;
                                        graphics.DrawImage(postnetBitmap, 0, yOffset);
                                    }

                                    // Save the combined canvas as a TIFF file.
                                    canvas.Save(outputPath, ImageFormat.Tiff);
                                }
                            }
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Multi-barcode image saved to: {outputPath}");
    }
}