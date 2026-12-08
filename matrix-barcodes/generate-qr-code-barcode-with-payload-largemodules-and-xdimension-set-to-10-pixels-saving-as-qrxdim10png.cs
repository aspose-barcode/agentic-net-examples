// Title: Generate QR Code with Custom XDimension
// Description: Creates a QR Code barcode containing the text "LargeModules" with a module size of 10 pixels and saves it as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation of QR Code barcodes, focusing on adjusting the XDimension (module size) property. This example uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, typical for developers needing custom-sized QR codes for printing or display.
// Prompt: Generate a QR Code barcode with payload "LargeModules" and XDimension set to 10 pixels, saving as QrXDim10.png.
// Tags: qr, barcode, generation, png, xdimension, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR Code with a specific XDimension and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "QrXDim10.png");

        // Initialize the barcode generator for a QR Code with the desired payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "LargeModules"))
        {
            // Set the module (XDimension) size to 10 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Save the generated QR Code as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR Code image has been saved.
        Console.WriteLine($"QR Code saved to {outputPath}");
    }
}