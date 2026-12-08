// Title: Generate a Code128 PNG barcode with custom colors
// Description: Demonstrates how to set the background color to yellow and the bar color to black when generating a Code128 barcode and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, BaseGenerationParameters, and BarcodeParameters to create customized barcodes. Typical scenarios include branding, product labeling, and visual emphasis where developers need to control colors and output formats. The snippet illustrates common steps: initializing the generator, configuring visual parameters, and exporting the image.
// Prompt: Set BaseGenerationParameters.BackColor to Color.Yellow and BarcodeParameters.BarColor to Color.Black, generate PNG barcode.
// Tags: code128, barcode generation, png, backcolor, barcolor, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Code128 barcode with custom colors and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the background color of the image to yellow.
            generator.Parameters.BackColor = Color.Yellow;

            // Set the color of the barcode bars to black.
            generator.Parameters.Barcode.BarColor = Color.Black;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}