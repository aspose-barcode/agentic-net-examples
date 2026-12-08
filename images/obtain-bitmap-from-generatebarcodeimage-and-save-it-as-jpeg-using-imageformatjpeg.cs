// Title: Generate Code128 barcode and save as JPEG image
// Description: Demonstrates generating a Code128 barcode using Aspose.BarCode, obtaining a Bitmap, and saving it as a JPEG file.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating how to use the BarcodeGenerator class to create barcodes, retrieve them as Aspose.Drawing.Bitmap, and persist them in common image formats such as JPEG. Developers often need to embed barcodes in documents, reports, or web pages, and this snippet shows the typical workflow of creating a barcode, accessing the bitmap, and saving it with a specific ImageFormat.
// Prompt: Obtain a Bitmap from GenerateBarCodeImage and save it as JPEG using ImageFormat.Jpeg.
// Tags: code128, barcode generation, jpeg, imageformat, aspose.barcode, bitmap, save image

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode and saves it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a temporary directory, generates a barcode,
    /// saves it as JPEG, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the JPEG image.
        string outputPath = Path.Combine(outputDir, "barcode.jpg");

        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Generate the barcode as a Bitmap object.
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Save the bitmap to the specified path using JPEG format.
                bitmap.Save(outputPath, ImageFormat.Jpeg);
            }
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}