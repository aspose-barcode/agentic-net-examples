// Title: Generate GS1 DataMatrix barcode with custom XDimension and save as PNG
// Description: Demonstrates how to create a GS1 DataMatrix barcode, set its X-dimension in pixels, and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and barcode parameters to produce product labeling barcodes. Developers commonly need to customize barcode size, symbology, and output format for packaging, inventory, and compliance scenarios. The code illustrates typical steps for creating a GS1 DataMatrix, adjusting visual properties, and exporting to an image file.
// Prompt: Set XDimension.Pixels to 8 for GS1 DataMatrix barcode and save PNG.
// Tags: gs1, datamatrix, barcode, generation, xdimension, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 DataMatrix barcode,
/// configures its X-dimension in pixels, and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path where the PNG image will be saved.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1datamatrix.png");

        // GS1 DataMatrix payload: Application Identifier (01) for GTIN, (21) for serial number, (30) for additional data.
        string codeText = "(01)12345678901231(21)ASPOSE(30)9876";

        // Initialize the barcode generator with GS1 DataMatrix symbology and the specified code text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, codeText))
        {
            // Set the X-dimension (module size) to 8 pixels.
            gen.Parameters.Barcode.XDimension.Pixels = 8f;

            // Save the generated barcode as a PNG image to the output path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"GS1 DataMatrix barcode saved to: {outputPath}");
    }
}