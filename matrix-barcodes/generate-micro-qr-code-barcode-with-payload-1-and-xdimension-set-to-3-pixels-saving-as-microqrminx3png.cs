// Title: Generate Micro QR Code with custom XDimension
// Description: Demonstrates creating a Micro QR Code barcode with payload "1", setting the module size (XDimension) to 3 pixels, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.MicroQR. It shows configuring barcode parameters such as XDimension, a common requirement when developers need precise control over QR code module size for printing or display. Typical use cases include generating compact QR codes for product labeling, inventory tracking, or mobile scanning applications.
// Prompt: Generate a Micro QR Code barcode with payload "1" and XDimension set to 3 pixels, saving as MicroQrMinX3.png.
// Tags: microqr, barcode, generation, png, xdimension, aspose.barcode, csharp

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a Micro QR Code with a specific XDimension and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates the barcode, configures its size, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "MicroQrMinX3.png";

        // Initialize the barcode generator with Micro QR symbology and payload "1".
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.MicroQR, "1"))
        {
            // Set the module size (XDimension) to 3 pixels.
            gen.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated barcode as a PNG image.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Micro QR Code saved to {outputPath}");
    }
}