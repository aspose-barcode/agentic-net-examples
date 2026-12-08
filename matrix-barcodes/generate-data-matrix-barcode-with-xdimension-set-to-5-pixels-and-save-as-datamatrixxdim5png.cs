// Title: Generate Data Matrix barcode with custom XDimension
// Description: This example creates a Data Matrix barcode, sets the X-dimension to 5 pixels, and saves it as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation for 2D symbologies. It uses the BarcodeGenerator class with EncodeTypes to define the symbology, configures barcode parameters such as XDimension, and saves the result in a common image format. Developers working with barcode creation, especially Data Matrix, often need to control module size for printing or scanning requirements.
// Prompt: Generate a Data Matrix barcode with XDimension set to 5 pixels and save as DataMatrixXDim5.png.
// Tags: data matrix, barcode generation, xdimension, png, aspose.barcode, c#

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Data Matrix barcode with a specific X-dimension
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputFile = "DataMatrixXDim5.png";

        // Initialize the barcode generator for Data Matrix symbology with sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample"))
        {
            // Set the X-dimension (module size) to 5 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode has been saved.
        Console.WriteLine($"Barcode saved to {outputFile}");
    }
}