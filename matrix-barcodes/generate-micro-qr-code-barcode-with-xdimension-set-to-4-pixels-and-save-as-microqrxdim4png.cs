// Title: Generate Micro QR Code with Custom XDimension
// Description: Demonstrates creating a Micro QR Code barcode, setting the X-dimension to 4 pixels, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.MicroQR. Developers often need to customize barcode appearance, such as X-dimension, for scanning reliability and visual requirements. Typical use cases include generating compact QR codes for product labeling, packaging, or mobile applications, where precise module sizing is crucial.
// Prompt: Generate a Micro QR Code barcode with XDimension set to 4 pixels and save as MicroQrXDim4.png.
// Tags: microqr, xdimension, png, barcode-generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Micro QR Code barcode with a custom X-dimension.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a Micro QR Code, configures its X-dimension,
    /// saves the barcode as a PNG file, and writes the output path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MicroQrXDim4.png");

        // Initialize the barcode generator for Micro QR symbology with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MicroQR, "ASPOSE"))
        {
            // Set the X-dimension (module size) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Micro QR Code saved to: {outputPath}");
    }
}