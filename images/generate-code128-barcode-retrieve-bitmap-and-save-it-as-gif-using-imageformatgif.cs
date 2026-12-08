// Title: Generate Code128 Barcode and Save as GIF
// Description: This example creates a Code128 barcode, converts it to a bitmap, and saves the image as a GIF file.
// Category-Description: Demonstrates basic barcode generation using Aspose.BarCode. It covers creating a BarcodeGenerator with EncodeTypes.Code128, rendering the barcode to a Bitmap via GenerateBarCodeImage, and persisting the image using Aspose.Drawing.Imaging.ImageFormat. Developers often use these APIs to produce barcodes for labeling, inventory, or shipping applications.
// Prompt: Generate a Code128 barcode, retrieve a Bitmap, and save it as GIF using ImageFormat.Gif.
// Tags: code128, barcode generation, gif, imageformat, aspose.barcode, aspose.drawing, bitmap, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Code128 barcode and saving it as a GIF image.
/// </summary>
class Program
{
    /// <summary>
    /// Creates output directory, generates barcode, saves as GIF, and writes the path to console.
    /// </summary>
    static void Main()
    {
        // Define and create the output directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the resulting GIF image.
        string outputPath = Path.Combine(outputDir, "code128.gif");

        // Initialize the barcode generator for Code128 with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Generate the barcode image as a Bitmap.
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Save the Bitmap to the specified path in GIF format.
                bitmap.Save(outputPath, ImageFormat.Gif);
            }
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}