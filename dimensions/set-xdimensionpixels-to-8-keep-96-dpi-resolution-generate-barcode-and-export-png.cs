// Title: Generate Code128 barcode PNG with custom XDimension
// Description: Demonstrates setting the XDimension in pixels to 8 while keeping a 96 dpi resolution, generating a Code128 barcode and exporting it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode appearance using the BarcodeGenerator class. It covers typical use cases such as creating printable barcodes for product labeling, inventory tracking, and point‑of‑sale systems. Developers often need to adjust dimensions, resolution, and output formats, leveraging classes like BarcodeGenerator, EncodeTypes, and BarCodeImageFormat.
// Prompt: Set XDimension.Pixels to 8, keep 96 dpi resolution, generate barcode and export PNG.
// Tags: code128, barcode, generation, png, xdimension, resolution, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode, customizes its XDimension,
/// maintains a 96 dpi resolution, and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the XDimension (module width) to 8 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 8f;

            // Keep the default resolution of 96 dpi (explicitly set for clarity).
            generator.Parameters.Resolution = 96f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}