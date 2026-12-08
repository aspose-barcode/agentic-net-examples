// Title: Create UPC-A DataBar Coupon barcode with QR overlay
// Description: Demonstrates generating a UPC‑A barcode that includes a GS1 DataBar coupon and overlaying a QR code on it using Aspose.BarCode and Aspose.Drawing.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, showing how to combine multiple symbologies into a single image. It uses BarcodeGenerator, EncodeTypes, and graphics classes (Bitmap, Graphics) to compose barcodes, a common task when creating promotional labels that need both product and coupon information. Developers often need to merge barcodes for packaging, marketing, or inventory applications.
// Prompt: Create a UPC‑A barcode with a DataBar coupon, then overlay a QR code using a graphics library.
// Tags: upc-a, databar, coupon, qr, barcode generation, image composition, aspose.barcode, aspose.drawing, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a UPC‑A barcode with a GS1 DataBar coupon and overlaying a QR code,
/// then saving the combined image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcodes, composes them, and writes the result to disk.
    /// </summary>
    static void Main()
    {
        // Prepare the output directory and file path
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "CombinedBarcode.png");

        // Generate the UPC-A barcode that includes a DataBar coupon
        using (var upcGenerator = new BarcodeGenerator(EncodeTypes.UpcaGs1DatabarCoupon, "123456789012(8110)ASPOSE"))
        {
            // Set the X-dimension (module width) for better readability
            upcGenerator.Parameters.Barcode.XDimension.Pixels = 2f;

            using (Bitmap upcBitmap = upcGenerator.GenerateBarCodeImage())
            {
                // Generate a QR code to be overlaid on the UPC-A barcode
                using (var qrGenerator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Text"))
                {
                    // Configure QR code size and error correction level
                    qrGenerator.Parameters.Barcode.XDimension.Pixels = 2f;
                    qrGenerator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

                    using (Bitmap qrBitmap = qrGenerator.GenerateBarCodeImage())
                    {
                        // Create a new bitmap that will hold the combined image
                        using (Bitmap combinedBitmap = new Bitmap(upcBitmap.Width, upcBitmap.Height))
                        {
                            using (Graphics graphics = Graphics.FromImage(combinedBitmap))
                            {
                                // Draw the UPC-A barcode as the background
                                graphics.DrawImage(upcBitmap, 0, 0);

                                // Calculate position for the QR code at the bottom‑right corner with a margin
                                int margin = 10;
                                int qrX = upcBitmap.Width - qrBitmap.Width - margin;
                                int qrY = upcBitmap.Height - qrBitmap.Height - margin;

                                // Overlay the QR code onto the background image
                                graphics.DrawImage(qrBitmap, qrX, qrY);
                            }

                            // Save the combined image as a PNG file
                            combinedBitmap.Save(outputPath, ImageFormat.Png);
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Combined barcode saved to: {outputPath}");
    }
}