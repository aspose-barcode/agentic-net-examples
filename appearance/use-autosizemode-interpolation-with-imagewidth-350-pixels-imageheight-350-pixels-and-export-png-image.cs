// Title: Generate DataMatrix barcode with Interpolation AutoSize and PNG export
// Description: Demonstrates creating a DataMatrix barcode, configuring AutoSizeMode to Interpolation, setting image dimensions, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes, AutoSizeMode, and BarCodeImageFormat. Typical use cases include generating barcodes for product labeling, inventory tracking, and document automation. Developers often need to control image size and scaling behavior to meet layout requirements, and this snippet illustrates those common tasks.
// Prompt: Use AutoSizeMode Interpolation with ImageWidth 350 pixels, ImageHeight 350 pixels, and export PNG image.
// Tags: datamatrix, autosizemode, interpolation, png, aspose.barcode, barcode generation, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataMatrix barcode image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates a barcode, configures size and scaling, and saves it as PNG.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Create a BarcodeGenerator for DataMatrix symbology with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ASPOSE"))
        {
            // Set the auto‑size mode to Interpolation for smoother scaling.
            generator.Parameters.AutoSizeMode = AutoSizeMode.Interpolation;

            // Specify the target image dimensions in pixels.
            generator.Parameters.ImageWidth.Pixels = 350f;
            generator.Parameters.ImageHeight.Pixels = 350f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }
}