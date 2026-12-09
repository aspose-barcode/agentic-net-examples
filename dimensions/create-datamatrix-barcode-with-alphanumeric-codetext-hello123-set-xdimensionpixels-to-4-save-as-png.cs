// Title: Generate a DataMatrix barcode and save as PNG
// Description: This example creates a DataMatrix barcode with the alphanumeric text "HELLO123", sets the module size to 4 pixels, and saves the image as a PNG file.
// Category-Description: Demonstrates basic barcode generation using Aspose.BarCode. The example utilizes the BarcodeGenerator class with EncodeTypes to create a DataMatrix symbol, configures visual parameters via the Parameters.Barcode object, and saves the result in a common image format. Developers looking for quick code snippets to generate, customize, and export barcodes such as QR, Code128, or DataMatrix will find this pattern useful.
// Prompt: Create a DataMatrix barcode with alphanumeric CodeText "HELLO123", set XDimension.Pixels to 4, save as PNG.
// Tags: datamatrix, barcode, generation, png, xdimension, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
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
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "datamatrix.png");

        // Create a BarcodeGenerator for DataMatrix with the specified code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "HELLO123"))
        {
            // Set the module (X) dimension to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode image as PNG to the output path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}