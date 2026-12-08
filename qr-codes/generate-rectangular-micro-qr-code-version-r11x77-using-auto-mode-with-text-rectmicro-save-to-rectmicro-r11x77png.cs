// Title: Generate Rectangular Micro QR Code (R11x77) and Save as PNG
// Description: Demonstrates how to create a Rectangular Micro QR Code of version R11x77 with the text "RectMicro" using Aspose.BarCode and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.RectMicroQR. It shows how to configure QR code parameters such as module size and specific RectMicro QR versions. Developers commonly use these APIs to embed compact, high‑density barcodes in product packaging, inventory labels, or mobile applications where space is limited.
// Prompt: Generate Rectangular Micro QR Code version R11x77 using Auto mode with text "RectMicro", save to "rectmicro_r11x77.png".
// Tags: rectangular micro qr, microqr, barcode generation, png, aspose.barcode, c#

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Rectangular Micro QR Code (R11x77) and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputPath = "rectmicro_r11x77.png";

        // Initialize the barcode generator with RectMicroQR symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.RectMicroQR, "RectMicro"))
        {
            // Optional: set the module (pixel) size for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Specify the Rectangular Micro QR version (R11x77) to control dimensions.
            generator.Parameters.Barcode.QR.RectMicroQrVersion = RectMicroQRVersion.R11x77;

            // Save the generated barcode image in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Rectangular Micro QR Code saved to: {outputPath}");
    }
}