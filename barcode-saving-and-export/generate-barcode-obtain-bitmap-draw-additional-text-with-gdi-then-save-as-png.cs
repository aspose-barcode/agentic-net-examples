// Title: Generate Code128 barcode, add custom text with GDI+, and save as PNG
// Description: This example creates a Code128 barcode, renders it to a bitmap, draws extra text using GDI+, and writes the result to a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation combined with Aspose.Drawing graphics operations. The example uses BarcodeGenerator to produce a barcode image, then employs GDI+ (Graphics, Font, SolidBrush) to overlay additional information. Typical scenarios include annotating barcodes with human‑readable text, branding, or instructions before saving to common image formats like PNG.
// Prompt: Generate a barcode, obtain a Bitmap, draw additional text with GDI+, then save as PNG.
// Tags: code128, barcode generation, gdi+, drawing, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to generate a barcode, annotate it with custom text using GDI+, and save the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a Code128 barcode, adds extra text, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode_with_text.png");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Generate the barcode image as a bitmap.
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Create a Graphics object to draw on the bitmap.
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Define the font for the additional text.
                    using (Font font = new Font("Arial", 12f))
                    {
                        // Define a solid black brush for drawing the text.
                        using (SolidBrush brush = new SolidBrush(Color.Black))
                        {
                            // Position the text near the bottom-left corner of the image.
                            float x = 10f;
                            float y = bitmap.Height - 30f;

                            // Draw the custom string onto the bitmap.
                            graphics.DrawString("Additional Text", font, brush, new PointF(x, y));
                        }
                    }
                }

                // Save the modified bitmap to a PNG file.
                using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    bitmap.Save(fs, ImageFormat.Png);
                }
            }
        }

        // Inform the user where the image was saved.
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }
}