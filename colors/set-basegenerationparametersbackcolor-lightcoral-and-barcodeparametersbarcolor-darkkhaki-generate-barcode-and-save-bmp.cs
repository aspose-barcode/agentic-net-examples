// Title: Generate Code128 barcode with custom colors and save as BMP
// Description: Demonstrates how to set background and bar colors for a Code128 barcode using Aspose.BarCode, then save the image as a BMP file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, BaseGenerationParameters, and BarcodeParameters to customize the visual appearance of barcodes. Typical scenarios include branding, UI integration, and printing where specific colors are required. Developers often need to adjust colors, size, and format before exporting the barcode image.
// Prompt: Set BaseGenerationParameters.BackColor LightCoral and BarcodeParameters.BarColor DarkKhaki, generate barcode, and save BMP.
// Tags: code128, barcode generation, bmp, aspose.barcode, color customization

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode with custom background and bar colors,
/// then saves the result as a BMP image file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output BMP file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.bmp");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Set the background color of the generated image to LightCoral.
            generator.Parameters.BackColor = Color.LightCoral;

            // Set the color of the barcode bars to DarkKhaki.
            generator.Parameters.Barcode.BarColor = Color.DarkKhaki;

            // Save the generated barcode as a BMP file to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Output the location of the saved barcode image to the console.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}