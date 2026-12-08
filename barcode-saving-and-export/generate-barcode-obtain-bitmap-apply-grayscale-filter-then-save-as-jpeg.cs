// Title: Generate Code128 barcode, convert to grayscale bitmap, and save as JPEG
// Description: This example creates a Code128 barcode, converts the generated image to a grayscale bitmap, and saves it as a JPEG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation combined with Aspose.Drawing image processing. It shows how to use BarcodeGenerator, Bitmap, Graphics, and ImageAttributes to manipulate barcode images—common tasks include applying filters, resizing, or format conversion before saving. Developers working with barcode rendering and custom image effects can reference this pattern for similar scenarios.
// Prompt: Generate a barcode, obtain a Bitmap, apply a grayscale filter, then save as JPEG.
// Tags: code128, barcode generation, grayscale, jpeg, aspose.barcode, aspose.drawing, image processing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Code128 barcode, converting it to a grayscale bitmap, and saving it as a JPEG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, applies grayscale filter, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Prepare output directory in the temporary folder
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeExample");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the resulting JPEG file
        string barcodePath = Path.Combine(outputDir, "barcode_gray.jpg");

        // Generate a Code128 barcode image
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456789"))
        {
            using (Bitmap originalBitmap = generator.GenerateBarCodeImage())
            {
                // Create a new bitmap that will hold the grayscale version
                using (Bitmap grayBitmap = new Bitmap(originalBitmap.Width, originalBitmap.Height))
                {
                    using (Graphics graphics = Graphics.FromImage(grayBitmap))
                    {
                        // Define a grayscale color matrix
                        float[][] matrixElements = new float[][]
                        {
                            new float[] {0.3f, 0.3f, 0.3f, 0f, 0f},
                            new float[] {0.59f, 0.59f, 0.59f, 0f, 0f},
                            new float[] {0.11f, 0.11f, 0.11f, 0f, 0f},
                            new float[] {0f, 0f, 0f, 1f, 0f},
                            new float[] {0f, 0f, 0f, 0f, 1f}
                        };
                        using (var attributes = new ImageAttributes())
                        {
                            var colorMatrix = new ColorMatrix(matrixElements);
                            attributes.SetColorMatrix(colorMatrix);

                            // Draw the original image onto the new bitmap using the grayscale matrix
                            graphics.DrawImage(
                                originalBitmap,
                                new Rectangle(0, 0, originalBitmap.Width, originalBitmap.Height),
                                0,
                                0,
                                originalBitmap.Width,
                                originalBitmap.Height,
                                GraphicsUnit.Pixel,
                                attributes);
                        }
                    }

                    // Save the grayscale bitmap as a JPEG file
                    grayBitmap.Save(barcodePath, ImageFormat.Jpeg);
                }
            }
        }

        Console.WriteLine($"Grayscale barcode saved to: {barcodePath}");
    }
}