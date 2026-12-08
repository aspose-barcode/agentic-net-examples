// Title: Generate Code128 Barcode with Custom Color and Save as PNG
// Description: Demonstrates how to create a Code128 barcode, set a custom bar color using Color.FromArgb, and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce barcodes. Typical scenarios include creating labeled assets, inventory tags, or shipping marks where custom visual styling is required. Developers often need to customize colors, formats, and output types, making this a common reference for barcode creation tasks.
// Prompt: Use Color.FromArgb(128,64,192) for BarcodeParameters.BarColor, generate barcode, and write PNG.
// Tags: code128, barcode, generation, color, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode with a custom bar color and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, applies the color, saves the file, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired data string.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the bar color to a custom ARGB value (128, 64, 192).
            generator.Parameters.Barcode.BarColor = Color.FromArgb(128, 64, 192);

            // Save the generated barcode image as a PNG file to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}