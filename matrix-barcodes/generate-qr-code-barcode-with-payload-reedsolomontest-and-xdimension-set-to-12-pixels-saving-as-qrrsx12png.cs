// Title: Generate QR Code with ReedSolomonTest payload and custom XDimension
// Description: Demonstrates creating a QR Code barcode using Aspose.BarCode, setting the XDimension to 12 pixels, and saving the image as PNG.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure QR Code parameters such as XDimension. It uses the BarcodeGenerator class with EncodeTypes.QR and shows typical steps: instantiate generator, adjust parameters, and save the result. Developers often need to customize size, error correction, or other QR Code settings for branding or scanning requirements.
// Prompt: Generate a QR Code barcode with payload "ReedSolomonTest" and XDimension set to 12 pixels, saving as QrRSX12.png.
// Tags: qr code, barcode generation, png, aspose.barcode, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a QR Code barcode with a specific payload and XDimension.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the QR Code and saves it to a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "QrRSX12.png");

        // Create a BarcodeGenerator for QR Code with the desired text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "ReedSolomonTest"))
        {
            // Set the module size (XDimension) to 12 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 12f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"QR Code saved to {outputPath}");
    }
}