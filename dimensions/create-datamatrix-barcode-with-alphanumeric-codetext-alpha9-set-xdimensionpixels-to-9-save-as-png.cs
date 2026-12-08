// Title: Create DataMatrix barcode with custom XDimension
// Description: Demonstrates generating a DataMatrix barcode with alphanumeric text, configuring the module size via XDimension in pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DataMatrix. It shows typical tasks such as setting barcode parameters (e.g., XDimension) and exporting to common image formats. Developers working on product labeling, inventory tracking, or QR/DataMatrix integration often need these steps to produce high‑quality barcodes programmatically.
// Prompt: Create a DataMatrix barcode with alphanumeric CodeText "ALPHA9", set XDimension.Pixels to 9, save as PNG.
// Tags: datamatrix, barcode generation, png, xdimension, aspose.barcode, csharp

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a DataMatrix barcode with specific XDimension settings and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its size, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "DataMatrix_ALPA9.png";

        // Initialize the barcode generator for DataMatrix with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ALPHA9"))
        {
            // Set the module (X) dimension to 9 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 9f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}