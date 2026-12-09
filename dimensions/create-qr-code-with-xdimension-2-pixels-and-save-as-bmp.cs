// Title: Generate QR Code with 2-pixel XDimension and save as BMP
// Description: Demonstrates how to create a QR Code barcode with a 2-pixel module size (XDimension) using Aspose.BarCode and save the image as a BMP file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of the BarcodeGenerator class with QR Code symbology. It shows how to configure barcode parameters such as XDimension and export the result to a bitmap format. Developers working with barcode creation for printing, labeling, or embedding in applications often need to adjust module size and choose appropriate image formats.
// Prompt: Create a QR Code with XDimension 2 pixels and save as BMP.
// Tags: qr code, xdimension, bmp, barcode generation, aspose.barcode, encode types, image format

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR Code with a 2‑pixel XDimension and saving it as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output BMP file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "qr.bmp");

        // Create a BarcodeGenerator for QR Code symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
        {
            // Set the module size (XDimension) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a BMP image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the QR code image has been saved.
        Console.WriteLine($"QR code saved to {outputPath}");
    }
}