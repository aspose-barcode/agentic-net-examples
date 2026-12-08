// Title: Generate a GS1 DataMatrix barcode, convert to grayscale, and export as TIFF
// Description: Demonstrates how to create a GS1 DataMatrix barcode with Aspose.BarCode, apply a simple grayscale filter, and save the image as a TIFF file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and image processing category. It showcases the use of BarcodeGenerator (EncodeTypes.GS1DataMatrix) and Aspose.Drawing to manipulate bitmap pixels, a common task when customizing barcode appearance before saving in formats like TIFF, PNG, or JPEG.
// Prompt: Create a GS1 DataMatrix barcode, apply a grayscale filter, and save the result as a TIFF image.
// Tags: gs1, datamatrix, barcode, grayscale, tiff, aspose.barcode, aspose.drawing, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates creating a GS1 DataMatrix barcode, applying a grayscale filter, and saving it as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, processes the image, and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output TIFF file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1_datamatrix.tiff");

        // Initialize the barcode generator for GS1 DataMatrix with sample data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, "(01)12345678901231"))
        {
            // Optional: set the module (pixel) size for higher resolution
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Generate the barcode as a bitmap image
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Apply a manual grayscale filter by iterating over each pixel
                for (int y = 0; y < bitmap.Height; y++)
                {
                    for (int x = 0; x < bitmap.Width; x++)
                    {
                        Color pixel = bitmap.GetPixel(x, y);
                        int gray = (pixel.R + pixel.G + pixel.B) / 3;
                        Color grayColor = Color.FromArgb(pixel.A, gray, gray, gray);
                        bitmap.SetPixel(x, y, grayColor);
                    }
                }

                // Save the processed bitmap as a TIFF image
                bitmap.Save(outputPath, ImageFormat.Tiff);
            }
        }

        // Inform the user where the file was saved
        Console.WriteLine($"GS1 DataMatrix barcode saved to: {outputPath}");
    }
}