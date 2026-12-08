// Title: Generate PDF417 barcode with custom XDimension and save as PNG
// Description: This example creates a PDF417 barcode, sets the X-dimension to 6 pixels, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. It covers setting barcode parameters such as XDimension for PDF417 symbology and exporting the result to a PNG image. Developers working on document automation, inventory labeling, or mobile scanning often need to programmatically create barcodes with specific visual characteristics, making this example a useful reference for common generation scenarios.
// Prompt: Generate a PDF417 barcode with XDimension set to 6 pixels, then save as Pdf417XDim6.png.
// Tags: pdf417, xdimension, barcode, generation, png, aspose.barcode, image

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a PDF417 barcode with a custom X-dimension
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Pdf417XDim6.png");

        // Initialize the barcode generator for PDF417 symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "1234567890"))
        {
            // Set the X-dimension (module width) to 6 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 6f;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}