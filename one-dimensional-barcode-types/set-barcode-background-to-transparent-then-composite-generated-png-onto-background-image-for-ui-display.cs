// Title: Generate Transparent Barcode and Composite onto Background Image
// Description: Demonstrates creating a Code128 barcode with a transparent background, then compositing it onto a solid‑color background and saving as PNG for UI display.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, showcasing how to use BarcodeGenerator, Bitmap, and Graphics classes to produce barcodes with custom visual properties. Typical use cases include overlaying barcodes on UI elements, creating printable labels, or generating dynamic graphics where the barcode must blend with existing backgrounds. Developers often need to control colors, transparency, and image composition, making this pattern a common building block in barcode‑related applications.
// Prompt: Set barcode background to transparent, then composite the generated PNG onto a background image for UI display.
// Tags: code128, barcode, transparent background, composite image, png, aspose.barcode, aspose.drawing, image generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a barcode with a transparent background,
/// compositing it onto a solid‑color background image, and saving the result as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a Code128 barcode, makes its background transparent,
    /// draws it centered on a light‑gray canvas, and writes the composite image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the composite PNG.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CompositeBarcode.png");

        // Initialize the barcode generator with Code128 symbology and sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the barcode's background to transparent.
            generator.Parameters.BackColor = Color.Transparent;
            // Optionally set the bar (foreground) color to black.
            generator.Parameters.Barcode.BarColor = Color.Black;

            // Generate the barcode image as a Bitmap.
            using (Bitmap barcodeBmp = generator.GenerateBarCodeImage())
            {
                // Determine background canvas size, ensuring a minimum dimension.
                int bgWidth = Math.Max(barcodeBmp.Width + 20, 300);
                int bgHeight = Math.Max(barcodeBmp.Height + 20, 150);

                // Create a new bitmap that will serve as the background canvas.
                using (Bitmap backgroundBmp = new Bitmap(bgWidth, bgHeight))
                {
                    // Fill the background canvas with a light‑gray solid color.
                    using (Graphics gBg = Graphics.FromImage(backgroundBmp))
                    {
                        gBg.Clear(Color.LightGray);
                    }

                    // Composite the barcode onto the background, centering it.
                    using (Graphics gComp = Graphics.FromImage(backgroundBmp))
                    {
                        int x = (bgWidth - barcodeBmp.Width) / 2; // Horizontal center position
                        int y = (bgHeight - barcodeBmp.Height) / 2; // Vertical center position
                        gComp.DrawImage(barcodeBmp, new Point(x, y));
                    }

                    // Save the final composite image as a PNG file.
                    backgroundBmp.Save(outputPath, ImageFormat.Png);
                }
            }
        }

        // Inform the user where the image was saved.
        Console.WriteLine($"Composite barcode image saved to: {outputPath}");
    }
}