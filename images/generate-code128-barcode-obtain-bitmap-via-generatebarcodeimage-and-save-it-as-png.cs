// Title: Generate Code128 Barcode and Save as PNG
// Description: This example creates a Code128 barcode from a numeric string, renders it to a bitmap, and writes the image to a PNG file.
// Category-Description: Demonstrates basic barcode generation using Aspose.BarCode. It covers the BarcodeGenerator class, EncodeTypes enumeration, and image export via GenerateBarCodeImage and Aspose.Drawing.Imaging. Typical use cases include creating product labels, shipping tags, or any application that requires programmatic barcode creation. Developers often need to generate a bitmap and save it in common image formats such as PNG.
// Prompt: Generate a Code128 barcode, obtain a Bitmap via GenerateBarCodeImage, and save it as PNG.
// Tags: code128, barcode generation, png, bitmap, aspose.barcode, aspose.drawing, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode, saves it, and reports the file location.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Initialize the barcode generator with Code128 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Generate the barcode image as a Bitmap.
            using (Bitmap bmp = generator.GenerateBarCodeImage())
            {
                // Create a file stream to write the PNG image.
                using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    // Save the bitmap to the file stream in PNG format.
                    bmp.Save(fs, ImageFormat.Png);
                }
            }
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}