// Title: Create Barcode with Text Positioned Above Bars (Code128)
// Description: Demonstrates generating a Code128 barcode where the human‑readable text is placed above the bars and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes, CodeLocation, and CodeTextParameters to customize barcode appearance. Typical use cases include creating printable labels, inventory tags, or UI elements where text placement matters. Developers often need to adjust text location, spacing, and output format when integrating barcodes into applications.
// Prompt: Create a barcode with custom text positioned above the bars (top placement).
// Tags: barcode, code128, text placement, above, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with the code text placed above the bars
/// and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CustomTextAbove.png");

        // Initialize the barcode generator with Code128 symbology and the desired code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "CustomText"))
        {
            // Set the human‑readable text location to appear above the barcode bars.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Above;

            // Optionally increase the spacing between the text and the bars for better readability.
            generator.Parameters.Barcode.CodeTextParameters.Space.Point = 10f;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}