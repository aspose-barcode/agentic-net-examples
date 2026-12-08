// Title: Generate rotated Code128 barcode with custom size and interpolation autosizing
// Description: This example creates a Code128 barcode, sets the image width and height to 250 px, rotates it 45°, and saves it as a PNG using the Interpolation auto‑size mode.
// Category-Description: Demonstrates Aspose.BarCode image generation features, focusing on barcode sizing, rotation, and AutoSizeMode. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, common for developers needing custom‑sized, rotated barcodes for printing or UI display. Suitable for scenarios like product labeling, inventory systems, and mobile scanning where precise dimensions and orientation are required.
// Prompt: Generate barcode with ImageWidth 250 pixels, ImageHeight 250 pixels, and RotationAngle 45 degrees, saving PNG file using AutoSizeMode.Interpolation.
// Tags: code128, barcode generation, image size, rotation, png, autosizemode, interpolation, aspnet, aspnetcore, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Program demonstrating barcode generation with custom dimensions, rotation, and interpolation autosizing.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and saves it to a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the auto‑size mode to use interpolation for smoother scaling.
            generator.Parameters.AutoSizeMode = AutoSizeMode.Interpolation;

            // Specify the image dimensions in pixels.
            generator.Parameters.ImageWidth.Pixels = 250f;
            generator.Parameters.ImageHeight.Pixels = 250f;

            // Rotate the barcode image by 45 degrees.
            generator.Parameters.RotationAngle = 45f;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode file.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}