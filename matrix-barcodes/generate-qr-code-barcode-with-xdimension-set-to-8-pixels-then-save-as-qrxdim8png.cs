// Title: Generate QR Code with custom XDimension and save as PNG
// Description: Demonstrates how to create a QR Code barcode, set its XDimension to 8 pixels, and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Developers commonly need to customize barcode size parameters such as XDimension for precise rendering, then export the result to common image formats like PNG for web or print usage.
// Prompt: Generate a QR Code barcode with XDimension set to 8 pixels, then save as QrXDim8.png.
// Tags: qr code, xdimension, png, aspose.barcode, generation, barcode symbology

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a QR Code barcode with a specific XDimension and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures XDimension, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "QrXDim8.png");

        // Initialize the barcode generator for QR Code with sample text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code"))
        {
            // Set the XDimension (module size) to 8 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 8;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR Code image has been saved.
        Console.WriteLine($"QR Code saved to: {outputPath}");
    }
}