// Title: Generate a DataMatrix barcode with custom X-dimension
// Description: Demonstrates creating a DataMatrix barcode with alphanumeric text "EPSILON13", setting the X-dimension to 13 pixels, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension for DataMatrix symbology. It uses the BarcodeGenerator class and its Parameters property to customize output, a common task for developers needing high‑resolution barcodes for printing or digital display.
// Prompt: Create a DataMatrix barcode with alphanumeric CodeText "EPSILON13", set XDimension.Pixels to 13, save as PNG.
// Tags: datamatrix, barcode, generation, xdimension, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataMatrix barcode with custom X-dimension and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DataMatrix_EPSILON13.png");

        // Initialize the barcode generator for DataMatrix with the specified code text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "EPSILON13"))
        {
            // Set the X-dimension (module size) to 13 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 13f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}