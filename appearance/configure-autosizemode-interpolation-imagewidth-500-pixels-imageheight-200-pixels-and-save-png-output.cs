// Title: Generate DataMatrix barcode with custom size and interpolation autosize
// Description: Demonstrates how to generate a DataMatrix barcode, set AutoSizeMode to Interpolation, define image dimensions, and save as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and image parameter settings. Typical use cases include creating barcodes with precise dimensions for printing or embedding in documents. Developers often need to control size, scaling mode, and output format when generating barcodes programmatically.
// Prompt: Configure AutoSizeMode Interpolation, ImageWidth 500 pixels, ImageHeight 200 pixels, and save PNG output.
// Tags: datamatrix, generation, png, autosizemode, image-size, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DataMatrix barcode with specific size settings
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates the barcode, configures image parameters, and writes the file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "barcode.png");

        // Create a BarcodeGenerator for DataMatrix symbology with the text "Sample".
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample"))
        {
            // Set the autosize mode to use interpolation for scaling.
            generator.Parameters.AutoSizeMode = AutoSizeMode.Interpolation;

            // Specify the desired image width and height in pixels.
            generator.Parameters.ImageWidth.Pixels = 500f;
            generator.Parameters.ImageHeight.Pixels = 200f;

            // Save the generated barcode as a PNG file to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}