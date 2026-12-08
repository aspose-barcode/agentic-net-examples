// Title: Generate Code128 barcode and save as PNG
// Description: Creates a Code128 barcode image from a string and saves it as a PNG file.
// Category-Description: This example demonstrates Aspose.BarCode generation capabilities, specifically using the BarcodeGenerator class to produce a bitmap image of a barcode. Developers commonly use this pattern to create barcodes for labels, receipts, or inventory systems, then persist the image in a desired format such as PNG via the Aspose.Drawing.Imaging.ImageFormat class.
// Prompt: Obtain a Bitmap from GenerateBarCodeImage and save it as PNG using ImageFormat.Png.
// Tags: code128, generate, png, barcodegenerator, bitmap, imageformat

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Code128 barcode and saving it as a PNG image file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode bitmap and writes it to a temporary PNG file.
    /// </summary>
    static void Main()
    {
        // Text to encode in the barcode.
        string codeText = "12345678";

        // Determine a temporary file path for the output PNG.
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Generate the barcode image as a Bitmap object.
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Save the bitmap to the specified path in PNG format.
                bitmap.Save(outputPath, ImageFormat.Png);
            }
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}