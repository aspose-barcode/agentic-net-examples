// Title: Generate Data Matrix barcode with custom XDimension
// Description: Creates a Data Matrix barcode with payload "123ABC", sets the X-dimension to 6 pixels, and saves it as a PNG file.
// Category-Description: This example demonstrates how to use Aspose.BarCode for barcode generation, focusing on the BarcodeGenerator class with EncodeTypes.DataMatrix. It shows setting barcode parameters such as XDimension, a common requirement when controlling module size for printing or scanning. Developers working with barcode creation, customization, and image export will find this pattern useful for generating high‑quality barcodes in .NET applications.
// Prompt: Generate a Data Matrix barcode with payload "123ABC" and XDimension set to 6 pixels, saving as DataMatrixXDim6.png.
// Tags: data matrix, barcode generation, xdimension, png, aspose.barcode, c#

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Data Matrix barcode with a specific X-dimension and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its X-dimension, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputPath = "DataMatrixXDim6.png";

        // Initialize the barcode generator with Data Matrix symbology and the desired payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "123ABC"))
        {
            // Set the X-dimension (module width) to 6 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 6f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}