// Title: Generate Code128 barcode with custom dimensions and interpolation autosizing
// Description: Demonstrates creating a Code128 barcode, setting image width to 600 px, height to 100 px, using Interpolation auto‑size mode, and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating how to configure barcode size parameters and auto‑size behavior using the BarcodeGenerator class. Typical use cases include producing high‑resolution barcodes for printing or web display where exact dimensions are required. Developers often need to adjust ImageWidth, ImageHeight, and AutoSizeMode to fit layout constraints while preserving quality.
// Prompt: Generate barcode with ImageWidth 600 pixels, ImageHeight 100 pixels, AutoSizeMode Interpolation, and save PNG.
// Tags: code128, barcode, generation, imagewidth, imageheight, autosizemode, interpolation, png, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with custom dimensions and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a barcode, configures size and autosize mode, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the output file path
        string outputPath = "barcode.png";

        // Initialize the barcode generator with Code128 symbology and the data to encode
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set autosize mode to Interpolation for smoother scaling
            generator.Parameters.AutoSizeMode = AutoSizeMode.Interpolation;

            // Set the desired image width in pixels
            generator.Parameters.ImageWidth.Pixels = 600f;

            // Set the desired image height in pixels
            generator.Parameters.ImageHeight.Pixels = 100f;

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode has been saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}