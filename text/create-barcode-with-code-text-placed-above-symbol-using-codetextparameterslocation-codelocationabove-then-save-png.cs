// Title: Create Code128 barcode with code text positioned above the symbol and save as PNG
// Description: Demonstrates how to generate a Code128 barcode, place the human‑readable code text above the bars, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include creating product labels, inventory tags, and shipping marks where barcode symbology and customized code‑text placement are required. Developers often need to adjust code‑text location, spacing, and output format to meet branding or scanning requirements.
// Prompt: Create a barcode with code text placed above the symbol using CodeTextParameters.Location = CodeLocation.Above, then save PNG.
// Tags: code128, barcode, code text location, above, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with the code text displayed above the symbol
/// and saves the image as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists; create it if it does not.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "barcode_above.png");

        // Initialize the barcode generator with Code128 symbology and the desired code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ABC123"))
        {
            // Position the human‑readable code text above the barcode bars.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Above;

            // Set the spacing between the code text and the barcode to 5 points.
            generator.Parameters.Barcode.CodeTextParameters.Space.Point = 5f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}