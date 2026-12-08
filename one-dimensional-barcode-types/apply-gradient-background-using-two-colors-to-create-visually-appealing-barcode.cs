// Title: QR Code with Vertical Gradient Background
// Description: Demonstrates how to apply a two‑color vertical gradient as the background of a QR code barcode and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode image customization category, illustrating the use of BarcodeGenerator, Graphics, and drawing primitives to enhance barcode appearance. Typical use cases include branding, visual appeal, and integrating barcodes into UI designs where background styling is required. Developers often need to combine barcode generation with GDI+ drawing operations to produce customized graphics.
// Prompt: Apply a gradient background using two colors to create a visually appealing barcode.
// Tags: qr, gradient, png, barcodegenerator, graphics, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a QR code barcode with a vertical gradient background and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, applies the gradient, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gradient_barcode.png");

        // Initialize the barcode generator for a QR code with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Aspose Gradient"))
        {
            // Set the barcode background to transparent so the gradient shows through
            generator.Parameters.BackColor = Color.Transparent;

            // Generate the barcode image as a bitmap
            using (Bitmap barcodeBmp = generator.GenerateBarCodeImage())
            {
                // Create a new bitmap that will hold the gradient background and the barcode
                using (Bitmap finalBmp = new Bitmap(barcodeBmp.Width, barcodeBmp.Height))
                {
                    // Define the top and bottom colors of the vertical gradient
                    Color topColor = Color.FromArgb(255, 255, 200, 200);    // Light red
                    Color bottomColor = Color.FromArgb(255, 200, 200, 255); // Light blue

                    // Obtain a Graphics object to draw on the final bitmap
                    using (Graphics g = Graphics.FromImage(finalBmp))
                    {
                        // Draw the vertical gradient line by line
                        for (int y = 0; y < finalBmp.Height; y++)
                        {
                            // Calculate interpolation ratio for the current row
                            float ratio = (float)y / (finalBmp.Height - 1);

                            // Interpolate each color channel between top and bottom colors
                            int r = (int)(topColor.R * (1 - ratio) + bottomColor.R * ratio);
                            int gVal = (int)(topColor.G * (1 - ratio) + bottomColor.G * ratio);
                            int b = (int)(topColor.B * (1 - ratio) + bottomColor.B * ratio);
                            Color lineColor = Color.FromArgb(255, r, gVal, b);

                            // Draw a horizontal line with the interpolated color
                            using (Pen pen = new Pen(lineColor))
                            {
                                g.DrawLine(pen, 0, y, finalBmp.Width, y);
                            }
                        }

                        // Overlay the generated barcode on top of the gradient background
                        g.DrawImage(barcodeBmp, 0, 0);
                    }

                    // Save the composed image as a PNG file
                    finalBmp.Save(outputPath, ImageFormat.Png);
                }
            }
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode with gradient background saved to: {outputPath}");
    }
}