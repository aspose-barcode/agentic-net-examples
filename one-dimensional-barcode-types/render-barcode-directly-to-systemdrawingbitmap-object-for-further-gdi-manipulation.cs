// Title: Render barcode to a Bitmap and save as PNG
// Description: Demonstrates generating a Code128 barcode, drawing a red rectangle around it, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use BarcodeGenerator to create barcodes, manipulate the resulting System.Drawing.Bitmap with GDI+ (Graphics, Pen), and export the image. Typical use cases include preparing barcodes for printing, embedding in documents, or further graphic processing. Developers often need to render barcodes to in‑memory images, apply custom drawing, and save them in common formats.
// Prompt: Render barcode directly to a System.Drawing.Bitmap object for further GDI+ manipulation.
// Tags: barcode, code128, generation, bitmap, png, aspose.barcode, gdi+, drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a Code128 barcode, draws a red border around it, and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a barcode image, decorates it, and writes it to a temporary file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode.png");
        // Text to encode in the barcode.
        string codeText = "12345678";

        // Initialize the barcode generator with Code128 symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Generate the barcode as a Bitmap object.
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Obtain a Graphics object for drawing on the bitmap.
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    // Create a red pen with a thickness of 2 pixels.
                    using (Pen pen = new Pen(Color.Red, 2f))
                    {
                        // Draw a rectangle border around the entire bitmap.
                        graphics.DrawRectangle(pen, 0, 0, bitmap.Width - 1, bitmap.Height - 1);
                    }
                }

                // Save the modified bitmap to a PNG file.
                using (var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    bitmap.Save(fileStream, ImageFormat.Png);
                }
            }
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}