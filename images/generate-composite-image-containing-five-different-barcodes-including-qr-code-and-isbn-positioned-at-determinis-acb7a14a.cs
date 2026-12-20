// Title: Composite barcode image generation with Aspose.BarCode
// Description: Demonstrates creating a single bitmap that contains five different barcodes—including QR Code and ISBN—and saving the result as a GIF file.
// Category-Description: This example belongs to the Aspose.BarCode image composition category, showing how to generate individual barcodes with BarcodeGenerator, draw them onto a shared canvas using Aspose.Drawing, and export the combined image. Developers often need to place multiple symbologies on a single document for packaging, labeling, or UI purposes, and this pattern illustrates the typical workflow with Bitmap, Graphics, and image format handling.
// Prompt: Generate a composite image containing five different barcodes, including QR Code and ISBN, positioned at deterministic non-overlapping coordinates and save as GIF. Use a compatible local bitmap-composition backend.
// Tags: barcode, qr code, isbn, composite, gif, aspose.barcode, generation, bitmap, asp.net

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a composite image with multiple barcodes and saving it as a GIF.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a canvas, draws five barcodes at fixed positions, and writes the result to a GIF file.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the composite GIF image
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CompositeBarcodes.gif");

        // Set canvas dimensions (width x height) in pixels
        int canvasWidth = 800;
        int canvasHeight = 600;

        // Create a bitmap that will serve as the drawing canvas
        using (Bitmap canvas = new Bitmap(canvasWidth, canvasHeight, PixelFormat.Format32bppArgb))
        {
            // Obtain a Graphics object to draw on the canvas
            using (Graphics graphics = Graphics.FromImage(canvas))
            {
                // Fill the entire canvas with a white background
                graphics.Clear(Color.White);

                // Define the barcode specifications: type, data, and top‑left coordinates
                var specs = new (BaseEncodeType type, string text, int x, int y)[]
                {
                    (EncodeTypes.QR, "Hello QR", 20, 20),
                    (EncodeTypes.ISBN, "9780306406157", 420, 20),
                    (EncodeTypes.Code128, "CODE128", 20, 260),
                    (EncodeTypes.DataMatrix, "DM", 420, 260),
                    (EncodeTypes.Pdf417, "PDF417", 220, 460)
                };

                // Iterate over each specification, generate the barcode, and draw it onto the canvas
                foreach (var spec in specs)
                {
                    using (BarcodeGenerator generator = new BarcodeGenerator(spec.type, spec.text))
                    {
                        // Adjust X dimension for better visual size (optional)
                        generator.Parameters.Barcode.XDimension.Pixels = 3f;

                        // Render the barcode to a bitmap
                        using (Bitmap barcodeBmp = generator.GenerateBarCodeImage())
                        {
                            // Draw the barcode bitmap at the specified coordinates
                            graphics.DrawImage(barcodeBmp, spec.x, spec.y);
                        }
                    }
                }
            }

            // Save the final composite image as a GIF file
            canvas.Save(outputPath, ImageFormat.Gif);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Composite barcode image saved to: {outputPath}");
    }
}