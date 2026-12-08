// Title: Generate Code128 barcode with custom XDimension and no auto-sizing
// Description: This example creates a Code128 barcode, sets the X-dimension to 2 pixels, disables auto-sizing, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. It covers setting encoding type, adjusting visual parameters such as XDimension and AutoSizeMode, and exporting the result in PNG format. Developers creating product labels, inventory tags, or shipping documents often need to customize barcode size and appearance, making this pattern a common starting point for barcode generation tasks.
// Prompt: Generate barcode with XDimension 2 pixels, AutoSizeMode None, and save as PNG file.
// Tags: code128, xdimension, autosizemode, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with specific visual settings
/// and saves it as a PNG image file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Creates a barcode, configures its parameters, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Disable automatic sizing to allow manual control of dimensions.
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Set the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode image as a PNG file at the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}