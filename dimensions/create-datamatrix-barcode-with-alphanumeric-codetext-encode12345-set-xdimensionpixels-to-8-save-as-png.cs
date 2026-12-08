// Title: Generate DataMatrix Barcode and Save as PNG
// Description: Demonstrates creating a DataMatrix barcode with alphanumeric text, configuring its module size, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DataMatrix. Typical use cases include encoding product identifiers, serial numbers, or inventory data into DataMatrix symbols for printing or scanning. Developers often need to adjust XDimension for module size and export the barcode to common image formats such as PNG.
// Prompt: Create a DataMatrix barcode with alphanumeric CodeText "ENCODE12345", set XDimension.Pixels to 8, save as PNG.
// Tags: datamatrix, barcode, generation, png, xdimension, aspnet, aspnetcore, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataMatrix barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode, configures its size, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix.png");

        // Initialize the barcode generator with DataMatrix symbology and the desired alphanumeric text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ENCODE12345"))
        {
            // Set the module (X) dimension to 8 pixels to control barcode size.
            generator.Parameters.Barcode.XDimension.Pixels = 8;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}