// Title: Generate Code128 barcode with right-aligned text and save as PNG
// Description: Demonstrates how to create a Code128 barcode, align the human‑readable text to the right, and export the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and CodeTextParameters to customize barcode appearance. Typical use cases include creating product labels, shipping tags, or inventory codes where text alignment matters. Developers often need to adjust text positioning, image format, and output paths when integrating barcode generation into automated workflows.
// Prompt: Generate a barcode, set CodeTextParameters.Alignment to TextAlignment.Right, then export the PNG image.
// Tags: code128, barcode generation, text alignment, png output, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with right‑aligned text and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        // Ensure the directory exists.
        Directory.CreateDirectory(outputDirectory);
        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDirectory, "barcode_right_align.png");

        // Create a BarcodeGenerator for Code128 with the desired code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Align the human‑readable text to the right side of the barcode.
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Right;
            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image has been saved.
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }
}