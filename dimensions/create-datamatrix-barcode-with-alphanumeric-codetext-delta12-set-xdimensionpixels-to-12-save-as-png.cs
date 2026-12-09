// Title: Create DataMatrix barcode with custom X-dimension
// Description: Demonstrates generating a DataMatrix barcode with alphanumeric text "DELTA12", setting the module size via XDimension.Pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class together with EncodeTypes and BarCodeImageFormat to produce barcodes. Developers commonly need to customize barcode dimensions, encode specific data, and export images in various formats; this snippet shows the essential steps for those tasks.
// Prompt: Create a DataMatrix barcode with alphanumeric CodeText "DELTA12", set XDimension.Pixels to 12, save as PNG.
// Tags: datamatrix, barcode, generation, png, xdimension, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataMatrix barcode, configures its X-dimension,
/// and saves the image as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputFile = "DataMatrix_DELTA12.png";

        // Initialize the barcode generator with DataMatrix symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "DELTA12"))
        {
            // Set the module (X) dimension to 12 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 12f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputFile}");
    }
}