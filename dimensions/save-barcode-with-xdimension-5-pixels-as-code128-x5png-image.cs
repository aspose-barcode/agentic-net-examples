// Title: Save Code128 barcode with custom XDimension
// Description: Demonstrates generating a Code128 barcode, setting its X-dimension to 5 pixels, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create barcodes with specific visual properties. Typical use cases include producing barcodes for product labeling, inventory tracking, and point‑of‑sale systems where precise sizing is required. Developers often need to adjust dimensions, symbology, and output formats to meet scanning and printing standards.
// Prompt: Save the barcode with XDimension 5 pixels as "code128_x5.png" image.
// Tags: code128, barcode, xdimension, png, generation, aspose.barcode, image-output

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode, customizes its X-dimension,
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputFile = "code128_x5.png";

        // Create a BarcodeGenerator for Code128 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the X-dimension (module width) to 5 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode has been saved.
        Console.WriteLine($"Barcode saved to {outputFile}");
    }
}