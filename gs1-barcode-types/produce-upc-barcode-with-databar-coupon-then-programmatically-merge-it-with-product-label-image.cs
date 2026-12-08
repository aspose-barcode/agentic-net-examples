// Title: Generate UPC‑A DataBar Coupon and Merge with Product Label
// Description: Demonstrates creating a UPC‑A barcode with a GS1 DataBar coupon, then compositing it onto a product label image.
// Category-Description: This example belongs to the Aspose.BarCode generation and image manipulation category. It showcases the use of BarcodeGenerator (EncodeTypes.UpcaGs1DatabarCoupon) to produce a barcode, and Aspose.Drawing to create a blank label, draw text, and merge the barcode image. Typical scenarios include adding barcodes to product packaging, receipts, or promotional materials where developers need to combine generated barcodes with custom graphics.
// Prompt: Produce a UPC‑A barcode with a DataBar coupon, then programmatically merge it with a product label image.
// Tags: upc-a, databar, barcode generation, image merging, aspose.barcode, png, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a UPC‑A GS1 DataBar coupon barcode and merges it with a product label image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, creates a label, merges them, and saves the results.
    /// </summary>
    static void Main()
    {
        // Prepare output directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Paths for intermediate and final images
        string barcodePath = Path.Combine(outputDir, "upc_a_databar_coupon.png");
        string finalLabelPath = Path.Combine(outputDir, "product_label_with_barcode.png");

        // 1. Generate UPC-A barcode with DataBar coupon
        using (var generator = new BarcodeGenerator(EncodeTypes.UpcaGs1DatabarCoupon, "123456789012(8110)ASPOSE"))
        {
            // Set barcode module size (X-dimension) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save barcode to file (optional, also keep in memory)
            generator.Save(barcodePath, BarCodeImageFormat.Png);

            // 2. Create product label image (blank white background with product name)
            int labelWidth = 400;
            int labelHeight = 200;
            using (var labelBitmap = new Bitmap(labelWidth, labelHeight))
            {
                using (var graphics = Graphics.FromImage(labelBitmap))
                {
                    // Fill background with white color
                    graphics.Clear(Color.White);

                    // Draw product name text
                    using (var font = new Font("Helvetica", 12f))
                    using (var brush = new SolidBrush(Color.Black))
                    {
                        graphics.DrawString("Sample Product", font, brush, new PointF(10f, 10f));
                    }

                    // 3. Generate barcode image in memory
                    using (var barcodeBitmap = generator.GenerateBarCodeImage())
                    {
                        // Draw barcode onto label at desired position
                        int barcodeX = 10;
                        int barcodeY = 50;
                        graphics.DrawImage(barcodeBitmap, new Rectangle(barcodeX, barcodeY, barcodeBitmap.Width, barcodeBitmap.Height));
                    }
                }

                // Save the merged label image
                labelBitmap.Save(finalLabelPath, ImageFormat.Png);
            }
        }

        // Output file locations
        Console.WriteLine("Barcode generated at: " + barcodePath);
        Console.WriteLine("Merged product label saved at: " + finalLabelPath);
    }
}