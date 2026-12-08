// Title: Generate ITF6 Barcode as PNG with Custom Size
// Description: Demonstrates creating an ITF6 barcode, disabling auto‑size, setting a fixed bar height, and saving the image as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.ITF6. It shows typical operations such as configuring AutoSizeMode, adjusting BarHeight, and exporting the result to a PNG file—common tasks for developers needing precise barcode dimensions in .NET applications.
// Prompt: Create an ITF6 barcode, set AutoSizeMode None, BarHeight 90, generate PNG.
// Tags: itf6, barcode, generation, autosizemode, barheight, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ITF6 barcode image with custom sizing options.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates an ITF6 barcode, configures size parameters, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "ITF6.png");

        // Initialize the barcode generator with ITF6 symbology and the data to encode.
        using (var generator = new BarcodeGenerator(EncodeTypes.ITF6, "123456"))
        {
            // Disable automatic sizing so that custom dimensions are applied.
            generator.Parameters.AutoSizeMode = AutoSizeMode.None;

            // Set a fixed bar height of 90 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 90f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"ITF6 barcode saved to: {outputPath}");
    }
}