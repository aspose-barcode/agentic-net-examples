// Title: Generate DataMatrix Barcode with Custom X-Dimension and Save as PNG
// Description: This example creates a DataMatrix barcode with the alphanumeric text "BETA10", sets the module size to 10 pixels, and saves the image as a PNG file.
// Category-Description: Demonstrates basic barcode generation using Aspose.BarCode. It covers creating a BarcodeGenerator, configuring barcode parameters such as XDimension, and exporting the result to common image formats. Developers working with barcode creation, especially DataMatrix symbology, use these APIs to embed machine-readable data in applications, reports, or packaging.
// Prompt: Create a DataMatrix barcode with alphanumeric CodeText "BETA10", set XDimension.Pixels to 10, save as PNG.
// Tags: datamatrix, barcode, generation, xdimension, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataMatrix barcode, configures its X-dimension,
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix_BETA10.png");

        // Initialize the barcode generator for DataMatrix with the desired code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "BETA10"))
        {
            // Set the module (X) dimension to 10 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DataMatrix barcode saved to: {outputFile}");
    }
}