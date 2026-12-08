// Title: Generate DataMatrix barcode with custom XDimension and save as PNG
// Description: Demonstrates creating a DataMatrix barcode with alphanumeric text, adjusting the module size via XDimension, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension for DataMatrix symbology using the BarcodeGenerator class. Typical use cases include generating machine-readable labels for inventory, packaging, or tracking where precise module sizing is required. Developers often need to set encoding type, text, and image format before saving the barcode image.
// Prompt: Create a DataMatrix barcode with alphanumeric CodeText "GAMMA11", set XDimension.Pixels to 11, save as PNG.
// Tags: datamatrix, barcode generation, png, xdimension, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataMatrix barcode, configures its XDimension, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix_Gamma11.png");

        // Create a BarcodeGenerator for DataMatrix symbology with the specified alphanumeric text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "GAMMA11"))
        {
            // Set the module size (XDimension) to 11 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 11f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}