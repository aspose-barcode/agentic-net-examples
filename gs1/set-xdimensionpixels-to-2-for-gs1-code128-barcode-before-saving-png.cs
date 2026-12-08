// Title: Generate GS1 Code128 Barcode with Custom X-Dimension and Save as PNG
// Description: Demonstrates how to create a GS1 Code128 barcode, set its X-dimension to 2 pixels, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and barcode parameters such as XDimension. Typical scenarios include creating GS1-compliant barcodes for product labeling, where precise module size control is required. Developers often need to adjust XDimension to meet scanner specifications or printing constraints.
// Prompt: Set XDimension.Pixels to 2 for the GS1 Code128 barcode before saving PNG.
// Tags: gs1code128, barcode, xdimension, png, aspose.barcode, generation, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Code128 barcode,
/// configures its X-dimension, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1code128.png");

        // Create a BarcodeGenerator for GS1 Code128 with sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1Code128, "(01)12345678901231(21)ASPOSE"))
        {
            // Set the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}