// Title: Generate a GS1-128 barcode image with AI parentheses using Aspose.BarCode
// Description: Demonstrates how to configure BarcodeGenerator for GS1Code128, set a code text containing AI parentheses, and save the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical use cases include creating GS1-128 barcodes for product identification, inventory, and logistics. Developers often need to set specific symbology types, adjust dimensions, and output images in common formats.
// Prompt: Set BarcodeGenerator.BarcodeType to EncodeTypes.GS1Code128, include AI parentheses in codetext, and save the image.
// Tags: barcode, gs1code128, code128, generation, png, aspose.barcode, encode types, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1-128 barcode image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and saves it to a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1code128.png");

        // Initialize BarcodeGenerator with a base symbology (Code128) – will be overridden
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128))
        {
            // Set the specific GS1-128 symbology
            generator.BarcodeType = EncodeTypes.GS1Code128;

            // Provide code text that includes Application Identifier (AI) parentheses
            generator.CodeText = "(01)12345678901231";

            // Adjust the X-dimension (module width) to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the image was saved
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }
}