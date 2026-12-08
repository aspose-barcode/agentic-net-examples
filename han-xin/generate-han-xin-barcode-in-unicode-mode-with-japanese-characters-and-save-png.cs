// Title: Generate Han Xin barcode with Japanese characters and save as PNG
// Description: This example creates a Han Xin 2D barcode containing the Japanese greeting “こんにちは” using Unicode encoding and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation of a Han Xin barcode in Unicode mode. It showcases the use of BarcodeGenerator, EncodeTypes, and HanXinEncodeMode classes to encode non‑Latin characters, a common requirement for international applications. Developers often need to generate 2D barcodes with multilingual data and export them to image formats such as PNG.
// Prompt: Generate a Han Xin barcode in Unicode mode with Japanese characters “こんにちは” and save PNG.
// Tags: hanxin, unicode, barcode generation, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Han Xin barcode containing Japanese text and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Text to encode in the barcode (Japanese greeting)
        string text = "こんにちは";

        // Determine the full path for the output PNG file in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HanXin_Japanese.png");

        // Initialize the barcode generator for Han Xin symbology with the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, text))
        {
            // Set the encoding mode to Unicode to correctly handle Japanese characters
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.Unicode;

            // Generate the barcode image as a bitmap
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Save the bitmap to a PNG file at the specified location
                bitmap.Save(outputPath, ImageFormat.Png);
            }
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Han Xin barcode saved to: {outputPath}");
    }
}