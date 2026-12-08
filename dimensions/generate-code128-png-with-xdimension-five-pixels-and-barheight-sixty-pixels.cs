// Title: Generate Code128 barcode PNG with custom dimensions
// Description: Creates a Code128 barcode image saved as PNG, setting XDimension to five pixels and BarHeight to sixty pixels.
// Category-Description: This example belongs to the Aspose.BarCode generation category, demonstrating how to use the BarcodeGenerator class with EncodeTypes, AutoSizeMode, and barcode parameter settings. Typical use cases include creating barcodes for product labeling, inventory tracking, and shipping, where developers need precise control over barcode size and image format. The snippet showcases common steps such as initializing the generator, configuring dimensions, and saving the output.
// Prompt: Generate a Code128 PNG with XDimension five pixels and BarHeight sixty pixels.
// Tags: code128, barcode, generation, png, xdimension, barheight, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode PNG with specific XDimension and BarHeight settings using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and saves it to a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Initialize the BarcodeGenerator with Code128 symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Disable automatic sizing to allow manual dimension control.
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Set the X-dimension (module width) to 5 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Set the barcode bar height to 60 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 60f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Code128 barcode saved to: {outputPath}");
    }
}