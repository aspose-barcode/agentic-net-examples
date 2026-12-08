// Title: Generate GS1 DataMatrix barcode and save as PNG
// Description: Demonstrates creating a GS1 DataMatrix barcode with a specific code text and pixel X-dimension, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.GS1DataMatrix, configure barcode parameters such as XDimension, and export the result to common image formats. Developers working with product identification, inventory, or logistics often need to generate GS1 DataMatrix symbols for packaging and scanning solutions.
// Prompt: Generate a GS1 DataMatrix barcode with CodeText "(01)88888888888884" and XDimension.Pixels 4, then save PNG.
// Tags: gs1, datamatrix, barcode, generation, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a GS1 DataMatrix barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1datamatrix.png");

        // Create a BarcodeGenerator for GS1 DataMatrix with the required code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, "(01)88888888888884"))
        {
            // Set the X-dimension of the barcode modules to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"GS1 DataMatrix barcode saved to: {outputPath}");
    }
}