// Title: Generate GS1 QR Code and Save as PNG
// Description: Demonstrates how to create a GS1 QR Code barcode with a specific code text and X‑dimension, then save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.GS1QR. It shows how to configure barcode parameters such as XDimension and export the result to common image formats. Developers working with GS1 QR codes for product identification or inventory systems often need to generate and store barcode images programmatically.
// Prompt: Generate a GS1 QR Code barcode with CodeText "(01)99999999999997" and XDimension.Pixels 2, then save PNG.
// Tags: gs1qr,qr code,barcode generation,save png,aspose.barcode,xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 QR Code barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its X‑dimension, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1qr.png");

        // Initialize the barcode generator for GS1 QR Code with the required code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1QR, "(01)99999999999997"))
        {
            // Set the X‑dimension (module size) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}