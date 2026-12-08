// Title: Generate Code128 barcode and save BMP image
// Description: Demonstrates creating a Code128 barcode, converting it to a Bitmap, and saving the image as a BMP file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class to produce barcodes, retrieve them as System.Drawing-compatible Bitmap objects, and persist them using Aspose.Drawing.Imaging. Typical use cases include generating product labels, shipping tags, or inventory codes where BMP format is required. Developers often need to customize symbology, output format, and file handling, making this pattern a common reference.
// Prompt: Generate a Code128 barcode, retrieve a Bitmap, and save it as BMP using ImageFormat.Bmp.
// Tags: code128, barcode generation, bmp, imageformat, aspose.barcode, bitmap, fileoutput

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Code128 barcode and saving it as a BMP image file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, writes it to disk, and reports the location.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output BMP file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.bmp");

        // Create a BarcodeGenerator for Code128 symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Generate the barcode image as a Bitmap.
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Open a file stream for writing the BMP file.
                using (var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    // Save the bitmap to the stream using BMP format.
                    bitmap.Save(fileStream, ImageFormat.Bmp);
                }
            }
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}