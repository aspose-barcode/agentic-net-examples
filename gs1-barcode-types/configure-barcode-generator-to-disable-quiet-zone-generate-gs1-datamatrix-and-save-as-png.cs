// Title: Generate GS1 DataMatrix barcode without quiet zone and save as PNG
// Description: Demonstrates how to configure Aspose.BarCode to generate a GS1 DataMatrix barcode, minimize the quiet zone by setting padding to zero, and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include creating GS1 DataMatrix symbols for product identification, inventory tracking, and packaging. Developers often need to control visual margins (quiet zone) and output formats when integrating barcode creation into automated workflows.
// Prompt: Configure the barcode generator to disable the quiet zone, generate a GS1 DataMatrix, and save as PNG.
// Tags: gs1, datamatrix, barcode, generation, png, aspose.barcode, padding, quietzone

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a GS1 DataMatrix barcode with no quiet zone and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1DataMatrix.png");

        // Initialize a barcode generator for GS1 DataMatrix with sample GS1 data.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, "(01)12345678901231"))
        {
            // Reduce the quiet zone by setting all padding sides to zero pixels.
            // The API does not allow disabling the quiet zone entirely, but zero padding minimizes extra margins.
            generator.Parameters.Barcode.Padding.Left.Pixels = 0f;
            generator.Parameters.Barcode.Padding.Right.Pixels = 0f;
            generator.Parameters.Barcode.Padding.Top.Pixels = 0f;
            generator.Parameters.Barcode.Padding.Bottom.Pixels = 0f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"GS1 DataMatrix barcode saved to: {outputPath}");
    }
}