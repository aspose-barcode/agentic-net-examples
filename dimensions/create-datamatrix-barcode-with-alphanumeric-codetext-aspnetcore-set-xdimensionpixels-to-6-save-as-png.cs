// Title: Generate a DataMatrix barcode and save as PNG with custom XDimension
// Description: Demonstrates creating a DataMatrix barcode with alphanumeric text, configuring the module size, and saving the image as a PNG file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DataMatrix to produce barcodes. Typical use cases include encoding product identifiers, URLs, or custom strings for printing or digital display. Developers often need to adjust visual parameters such as XDimension and export the result in common image formats like PNG.
// Prompt: Create a DataMatrix barcode with alphanumeric CodeText "ASP.NETCORE", set XDimension.Pixels to 6, save as PNG.
// Tags: datamatrix, barcode, generation, png, aspose.barcode, xdimension, aspnetcore

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataMatrix barcode, configures its module size,
/// and saves the result as a PNG image file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix.png");

        // Initialize the barcode generator with DataMatrix symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ASP.NETCORE"))
        {
            // Set the X-dimension (module size) to 6 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 6f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}