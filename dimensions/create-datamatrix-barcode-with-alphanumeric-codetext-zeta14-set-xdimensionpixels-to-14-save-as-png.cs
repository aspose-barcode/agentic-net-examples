// Title: Generate DataMatrix Barcode with Custom X-Dimension and Save as PNG
// Description: Demonstrates creating a DataMatrix barcode with alphanumeric text, configuring the module size, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DataMatrix. Developers commonly need to customize barcode appearance (e.g., XDimension) and export the result to common image formats such as PNG. The snippet illustrates typical steps: instantiate the generator, adjust parameters, and save the output.
// Prompt: Create a DataMatrix barcode with alphanumeric CodeText "ZETA14", set XDimension.Pixels to 14, save as PNG.
// Tags: datamatrix, barcode, generation, png, xdimension, aspose.barcode, c#

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataMatrix barcode with custom X-dimension and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputFile = "DataMatrix_ZETA14.png";

        // Create a BarcodeGenerator for DataMatrix with the specified code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ZETA14"))
        {
            // Set the module (X) dimension to 14 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 14f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputFile}");
    }
}