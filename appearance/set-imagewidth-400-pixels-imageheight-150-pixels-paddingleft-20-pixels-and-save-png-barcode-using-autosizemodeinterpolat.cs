// Title: Generate Code128 Barcode with Custom Size and Padding
// Description: Demonstrates how to create a Code128 barcode, set image dimensions, apply left padding, and save it as a PNG using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce barcodes for labels, receipts, and inventory systems. Developers often need to control image size, padding, and output format when integrating barcodes into documents or UI components.
// Prompt: Set ImageWidth 400 pixels, ImageHeight 150 pixels, Padding.Left 20 pixels, and save PNG barcode using AutoSizeMode.Interpolation.
// Tags: code128, barcode generation, image size, padding, png, autosizemode, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode with custom image size,
/// left padding, and saves it as a PNG using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures size and padding, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the output file path.
        string outputPath = "barcode.png";

        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the auto‑size mode to use interpolation for smoother scaling.
            generator.Parameters.AutoSizeMode = AutoSizeMode.Interpolation;

            // Configure the image dimensions in pixels.
            generator.Parameters.ImageWidth.Pixels = 400f;
            generator.Parameters.ImageHeight.Pixels = 150f;

            // Apply left padding of 20 pixels.
            generator.Parameters.Barcode.Padding.Left.Pixels = 20f;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}