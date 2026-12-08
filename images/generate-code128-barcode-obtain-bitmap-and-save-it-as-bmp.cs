// Title: Generate Code128 barcode and save as BMP image
// Description: Demonstrates creating a Code128 barcode, converting it to a Bitmap, and persisting it as a BMP file.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and Aspose.Drawing Bitmap/ImageFormat classes. Typical use cases include generating printable barcode images for inventory, shipping, or retail applications. Developers often need to create barcode graphics and save them in various raster formats such as BMP, PNG, or JPEG.
// Prompt: Generate a Code128 barcode, obtain a Bitmap, and save it as BMP.
// Tags: code128, barcode, generation, bitmap, bmp, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Entry point for the Code128 barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Code128 barcode, converts it to a Bitmap, and saves it as a BMP file.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);
        // Build the full path for the BMP file to be saved
        string bmpPath = Path.Combine(outputDir, "code128.bmp");

        // Initialize the barcode generator with Code128 symbology and the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Generate the barcode image as a Bitmap
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Save the Bitmap to disk in BMP format
                bitmap.Save(bmpPath, ImageFormat.Bmp);
            }
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to {bmpPath}");
    }
}