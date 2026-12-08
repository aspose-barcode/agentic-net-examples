// Title: Generate QR Code with Transparent Background for Image Overlay
// Description: Demonstrates creating a QR Code barcode with a fully transparent background, compositing it onto a semi‑transparent base image, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation and image manipulation category. It showcases the use of BarcodeGenerator (Aspose.BarCode.Generation) to produce QR Code images, and Aspose.Drawing classes (Bitmap, Graphics) to combine barcodes with other graphics. Typical use cases include overlaying barcodes on photos, UI elements, or printed materials where a transparent background is required. Developers often need to control colors, image formats, and positioning when integrating barcodes into custom graphics.
/// Prompt: Generate QR Code barcode and add a transparent background for overlay on images.
/// Tags: qr code, barcode generation, transparent background, image overlay, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a QR Code with a transparent background,
/// draws it onto a semi‑transparent base image, and saves the composite as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the QR Code, composes the final image,
    /// and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "QrOverlay.png");

        // Initialize a QR Code generator with the desired data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            // Configure the generator to use a fully transparent background.
            generator.Parameters.BackColor = Color.FromArgb(0, 0, 0, 0);
            // Set the QR Code bars to black (default, but shown explicitly).
            generator.Parameters.Barcode.BarColor = Color.Black;

            // Render the QR Code to a bitmap image.
            using (Bitmap qrBitmap = generator.GenerateBarCodeImage())
            {
                // Create a 400x400 pixel base bitmap with 32‑bit ARGB format.
                using (Bitmap baseBitmap = new Bitmap(400, 400, PixelFormat.Format32bppArgb))
                {
                    // Obtain a graphics object for drawing onto the base bitmap.
                    using (Graphics graphics = Graphics.FromImage(baseBitmap))
                    {
                        // Fill the base image with a light gray color that is semi‑transparent.
                        graphics.Clear(Color.FromArgb(200, 200, 200, 200));

                        // Calculate coordinates to center the QR Code on the base image.
                        int x = (baseBitmap.Width - qrBitmap.Width) / 2;
                        int y = (baseBitmap.Height - qrBitmap.Height) / 2;

                        // Draw the QR Code bitmap onto the base image at the calculated position.
                        graphics.DrawImage(qrBitmap, x, y, qrBitmap.Width, qrBitmap.Height);
                    }

                    // Save the combined image as a PNG file to preserve transparency.
                    using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        baseBitmap.Save(fs, ImageFormat.Png);
                    }
                }
            }
        }

        // Inform the user where the resulting image has been saved.
        Console.WriteLine($"QR code with transparent background saved to: {outputPath}");
    }
}