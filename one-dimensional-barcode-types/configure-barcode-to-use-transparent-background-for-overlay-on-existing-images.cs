// Title: Overlay Barcode with Transparent Background on an Image
// Description: Demonstrates generating a Code128 barcode with a transparent background and drawing it onto an existing PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation and image manipulation category. It shows how to use BarcodeGenerator (Aspose.BarCode.Generation) together with Aspose.Drawing to create a barcode image, set its background to transparent, and overlay it on another image. Typical scenarios include adding barcodes to product photos, documents, or UI elements without obscuring the underlying graphics. Developers often need to combine barcode rendering with custom graphics, control colors, and preserve image transparency.
// Prompt: Configure barcode to use a transparent background for overlay on existing images.
// Tags: barcode, code128, transparent background, overlay, image, png, aspose.barcode, aspose.drawing, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a barcode with a transparent background
/// and overlays it onto a base image, saving the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, merges it with a base image,
    /// and writes the combined image to a temporary location.
    /// </summary>
    static void Main()
    {
        // Define temporary file paths for the base image and the final output.
        string baseImagePath = Path.Combine(Path.GetTempPath(), "base.png");
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode_overlay.png");

        // --------------------------------------------------------------------
        // Create a simple base image (light gray rectangle) if it does not already exist.
        // --------------------------------------------------------------------
        if (!File.Exists(baseImagePath))
        {
            using (var baseBmp = new Bitmap(300, 200))
            {
                using (var g = Graphics.FromImage(baseBmp))
                {
                    g.Clear(Color.LightGray);
                }
                baseBmp.Save(baseImagePath, ImageFormat.Png);
            }
        }

        // --------------------------------------------------------------------
        // Generate a Code128 barcode with a transparent background and blue bars.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            generator.Parameters.BackColor = Color.Transparent;   // Make barcode background transparent
            generator.Parameters.Barcode.BarColor = Color.Blue;   // Set barcode bar color to blue

            // Save the barcode to a memory stream in PNG format (preserves transparency).
            using (var barcodeStream = new MemoryStream())
            {
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
                barcodeStream.Position = 0; // Reset stream position for reading.

                // --------------------------------------------------------------------
                // Load the base image and the generated barcode image.
                // --------------------------------------------------------------------
                using (var baseBmp = new Bitmap(baseImagePath))
                {
                    using (var barcodeBmp = new Bitmap(barcodeStream))
                    {
                        // Draw the barcode onto the base image at the desired coordinates.
                        using (var g = Graphics.FromImage(baseBmp))
                        {
                            int posX = 50; // X-coordinate for barcode placement
                            int posY = 50; // Y-coordinate for barcode placement
                            g.DrawImage(barcodeBmp, posX, posY, barcodeBmp.Width, barcodeBmp.Height);
                        }

                        // Save the combined image with the overlaid barcode.
                        baseBmp.Save(outputPath, ImageFormat.Png);
                    }
                }
            }
        }

        Console.WriteLine($"Overlay image saved to: {outputPath}");
    }
}