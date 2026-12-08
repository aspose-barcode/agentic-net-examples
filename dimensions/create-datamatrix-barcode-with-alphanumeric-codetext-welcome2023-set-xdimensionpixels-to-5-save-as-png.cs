// Title: Generate a DataMatrix barcode with custom X-dimension
// Description: Demonstrates creating a DataMatrix barcode with alphanumeric text "WELCOME2023", setting the module size, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DataMatrix. Developers commonly need to customize barcode dimensions (XDimension) and export images in various formats such as PNG, JPEG, or BMP for integration into documents, labels, or web applications.
// Prompt: Create a DataMatrix barcode with alphanumeric CodeText "WELCOME2023", set XDimension.Pixels to 5, save as PNG.
// Tags: datamatrix, barcode, generation, xdimension, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataMatrix barcode with custom X-dimension and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures its size, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix_WELCOME2023.png");

        // Initialize the barcode generator for DataMatrix symbology with the specified code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "WELCOME2023"))
        {
            // Set the module (X-dimension) size to 5 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}