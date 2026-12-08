// Title: Set XDimension.Pixels for GS1 DataMatrix barcode and save as PNG
// Description: Demonstrates how to configure the XDimension in pixels for a GS1 DataMatrix barcode using Aspose.BarCode and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on barcode appearance customization. It showcases the use of BarcodeGenerator, EncodeTypes, and Parameters.Barcode.XDimension to control module size, a common requirement when integrating barcodes into printed materials or digital media. Developers often need to adjust XDimension to meet scanning specifications or visual design guidelines.
// Prompt: Set XDimension.Pixels to 4 for GS1 DataMatrix barcode before saving PNG.
// Tags: gs1 datamatrix, xdimension, png, barcodegenerator, parameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 DataMatrix barcode,
/// sets its XDimension in pixels, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the PNG file to be saved.
        string outputPath = Path.Combine(outputDir, "GS1DataMatrix.png");

        // The data to encode, including the GS1 Application Identifier (01).
        string codeText = "(01)12345678901231";

        // Initialize the barcode generator for GS1 DataMatrix with the provided text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, codeText))
        {
            // Set the XDimension (module size) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"GS1 DataMatrix barcode saved to: {outputPath}");
    }
}