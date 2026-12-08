// Title: Generate Code16K Barcode and Save as PNG
// Description: Demonstrates creating a Code16K barcode, configuring its X-dimension in pixels, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes to produce barcodes. Typical use cases include creating barcodes for product labeling, inventory tracking, and shipping. Developers often need to adjust visual parameters such as XDimension and export the result in common image formats like PNG.
// Prompt: Create a Code16K barcode, set XDimension.Pixels to 4, and save PNG.
// Tags: code16k, barcode, generation, xdimension, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code16K barcode, sets its X-dimension, and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Code16K.png");

        // Initialize the barcode generator with the Code16K symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
        {
            // Set the X-dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}