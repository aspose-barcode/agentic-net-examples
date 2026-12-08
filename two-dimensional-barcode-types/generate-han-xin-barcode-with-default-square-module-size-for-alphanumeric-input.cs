// Title: Generate Han Xin barcode with default square module size
// Description: Demonstrates creating a Han Xin barcode for alphanumeric data using Aspose.BarCode and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.HanXin to produce two‑dimensional barcodes. Typical use cases include encoding alphanumeric identifiers for inventory, tracking, or authentication. Developers often need to generate barcode images, configure symbology settings, and save them in common image formats such as PNG, JPEG, or BMP.
// Prompt: Generate a Han Xin barcode with default square module size for alphanumeric input.
// Tags: hanxin, barcode, generation, png, aspose.barcode, encode types, 2d barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Han Xin barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define a temporary directory to store the generated image.
        string outputDir = Path.Combine(Path.GetTempPath(), "HanXinDemo");
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the PNG output.
        string outputPath = Path.Combine(outputDir, "hanxin.png");

        // Create a BarcodeGenerator for Han Xin symbology with the desired alphanumeric text.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, "ABC123"))
        {
            // Generate the barcode image as a Bitmap.
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Save the bitmap to the specified path in PNG format.
                bitmap.Save(outputPath, ImageFormat.Png);
            }
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Han Xin barcode saved to: {outputPath}");
    }
}