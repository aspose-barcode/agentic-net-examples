// Title: Generate Code128 barcode and save as TIFF
// Description: This example creates a Code128 barcode, renders it to a bitmap, and saves the image as a TIFF file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.Code128. The example shows how to obtain a Bitmap from the generator and persist it in TIFF format via Aspose.Drawing.Imaging.ImageFormat. Typical scenarios include creating machine‑readable labels, inventory tags, or shipping documents where high‑quality TIFF images are required. Developers working with barcode creation, image handling, or document automation often use these APIs to integrate barcode images into reports or print workflows.
// Prompt: Generate a Code128 barcode, retrieve a Bitmap, and save it as TIFF using ImageFormat.Tiff.
// Tags: code128, barcode, generation, tiff, imageformat, aspose.barcode, bitmap, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode and saves it as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output TIFF file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Code128Barcode.tiff");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Generate the barcode image as a Bitmap.
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Save the bitmap to the specified path in TIFF format.
                bitmap.Save(outputPath, ImageFormat.Tiff);
            }
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}