// Title: Generate Code39Extended Barcode and Save as PNG
// Description: Demonstrates creating a Code39Extended (Full ASCII) barcode, configuring its X-dimension to 3 pixels, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes to produce barcodes. Typical use cases include creating product labels, inventory tags, or any application requiring Code39Extended symbology. Developers often need to adjust visual parameters such as XDimension and export the result in common image formats like PNG.
// Prompt: Create a Code39Extended barcode, set XDimension to 3 pixels, and save as PNG.
// Tags: code39, barcode, generation, png, xdimension, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code39Extended barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its size, and writes the file to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code39.png");

        // Initialize the barcode generator with Code39FullASCII symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "Sample123"))
        {
            // Set the X-dimension (module width) to 3 pixels for finer resolution.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated barcode image as a PNG file at the specified location.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}