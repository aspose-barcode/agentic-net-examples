// Title: Generate QR Code without Quiet Zone and Save as BMP
// Description: This example creates a QR Code barcode with the quiet zone (padding) disabled and saves it as a BMP image file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for QR Code symbology, focusing on customizing barcode padding (quiet zone) and exporting to BMP format. The example uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, common in scenarios where precise barcode dimensions are required, such as embedding barcodes in limited-space graphics or UI elements.
// Prompt: Generate a QR Code barcode with quiet zone disabled and save as BMP.
// Tags: qr code, barcode generation, quiet zone, padding, bmp, aspose.barcode, encode types, image format

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR Code with no quiet zone and saves it as a BMP file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr.bmp");

        // Create a BarcodeGenerator for QR Code with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
        {
            // Disable the quiet zone by setting all padding sides to zero points.
            generator.Parameters.Barcode.Padding.Left.Point = 0f;
            generator.Parameters.Barcode.Padding.Top.Point = 0f;
            generator.Parameters.Barcode.Padding.Right.Point = 0f;
            generator.Parameters.Barcode.Padding.Bottom.Point = 0f;

            // Save the generated barcode as a BMP image.
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the BMP file was saved.
        Console.WriteLine($"QR Code saved to {outputPath}");
    }
}