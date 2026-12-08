// Title: Rotate barcode, adjust dimensions, and save as PNG
// Description: Demonstrates rotating a Code128 barcode 30 degrees, reducing bar width by 3 pixels, setting XDimension to 6 pixels, disabling auto‑size, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to customize barcode appearance using the BarcodeGenerator class. It covers common tasks such as setting rotation, XDimension, BarWidthReduction, and AutoSizeMode, which developers frequently need when integrating barcodes into graphics, labels, or reports. The snippet illustrates typical usage of EncodeTypes, BarCodeImageFormat, and related parameter objects for fine‑tuned barcode rendering.
// Prompt: Rotate barcode 30 degrees, set BarWidthReduction 3 pixels, and save PNG output. Use XDimension 6 pixels and AutoSizeMode.None.
// Tags: code128, rotation, barwidthreduction, xdimension, autosizemode, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a rotated Code128 barcode with custom dimensions and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, applies custom settings, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "RotatedBarcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456789"))
        {
            // Disable automatic sizing to allow manual dimension control.
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Rotate the barcode by 30 degrees.
            generator.Parameters.RotationAngle = 30f;

            // Set the X dimension (module width) to 6 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 6f;

            // Reduce the bar width by 3 pixels for a thinner appearance.
            generator.Parameters.Barcode.BarWidthReduction.Pixels = 3f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}