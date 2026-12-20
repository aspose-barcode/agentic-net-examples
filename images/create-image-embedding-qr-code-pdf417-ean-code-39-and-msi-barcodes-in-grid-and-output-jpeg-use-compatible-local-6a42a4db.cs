// Title: Generate a barcode grid image with QR, PDF417, EAN13, Code39, and MSI and save as JPEG
// Description: Demonstrates how to generate several barcode symbologies, arrange them in a grid, and output a single JPEG image using Aspose.BarCode and Aspose.Drawing.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, encoding parameters, and bitmap composition with Aspose.Drawing. Typical use cases include creating composite barcode sheets for printing, labeling, or UI display. Developers often need to combine multiple barcodes into one image, control colors, dimensions, and export to common image formats.
// Prompt: Create an image embedding QR Code, PDF417, EAN, Code 39, and MSI barcodes in a grid and output JPEG. Use a compatible local bitmap-composition backend.
// Tags: barcode, generation, qr, pdf417, ean13, code39, msi, jpeg, aspose.barcode, aspose.drawing, image-composition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a grid of various barcode types and saving the result as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates barcodes, composes them into a grid, and writes the final image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "BarcodesGrid.jpg");

        // Set final image dimensions
        int finalWidth = 1000;
        int finalHeight = 800;

        // Create the final bitmap that will hold the grid
        using (var finalBitmap = new Bitmap(finalWidth, finalHeight))
        {
            // Obtain a graphics object for drawing onto the bitmap
            using (var graphics = Graphics.FromImage(finalBitmap))
            {
                // Fill the background with white color
                graphics.Clear(Color.White);

                // Define the barcode types and their corresponding data
                var specs = new (BaseEncodeType type, string text)[]
                {
                    (EncodeTypes.QR, "https://example.com"),
                    (EncodeTypes.Pdf417, "PDF417 Sample Text"),
                    (EncodeTypes.EAN13, "1234567890128"),
                    (EncodeTypes.Code39, "CODE39"),
                    (EncodeTypes.MSI, "123456")
                };

                // Grid layout configuration
                int columns = 2;
                int rows = 3;
                int cellWidth = finalWidth / columns;
                int cellHeight = finalHeight / rows;

                // Iterate over each barcode specification and render it into the grid
                for (int i = 0; i < specs.Length; i++)
                {
                    int col = i % columns;
                    int row = i / columns;

                    int x = col * cellWidth;
                    int y = row * cellHeight;

                    // Generate the barcode image for the current specification
                    using (var generator = new BarcodeGenerator(specs[i].type, specs[i].text))
                    {
                        // Configure visual appearance
                        generator.Parameters.BackColor = Color.White;
                        generator.Parameters.Barcode.BarColor = Color.Black;
                        generator.Parameters.Barcode.XDimension.Point = 2f;
                        generator.Parameters.Barcode.FilledBars = false;
                        generator.Parameters.Barcode.ThrowExceptionWhenCodeTextIncorrect = false;

                        // Produce the barcode bitmap
                        using (var barcodeBmp = generator.GenerateBarCodeImage())
                        {
                            // Define destination rectangle within the grid cell, leaving a margin
                            var destRect = new Rectangle(x + 10, y + 10, cellWidth - 20, cellHeight - 20);
                            graphics.DrawImage(barcodeBmp, destRect);
                        }
                    }
                }
            }

            // Save the composed bitmap as a JPEG file
            finalBitmap.Save(outputPath, ImageFormat.Jpeg);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"Barcode grid image saved to: {outputPath}");
    }
}