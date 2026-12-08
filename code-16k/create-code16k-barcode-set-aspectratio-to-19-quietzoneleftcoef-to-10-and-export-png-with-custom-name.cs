// Title: Generate Code16K Barcode with Custom Aspect Ratio and Quiet Zone, Export as PNG
// Description: This example creates a Code16K barcode, configures its aspect ratio and quiet zone coefficients, and saves the image as a PNG file with a custom filename.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for the Code16K symbology. It shows how to adjust barcode parameters such as AspectRatio and QuietZone coefficients using the BarcodeGenerator and its Parameters API, then export the result to PNG. Useful for developers needing precise control over barcode dimensions in labeling, packaging, or inventory systems.
// Prompt: Create a Code16K barcode, set AspectRatio to 19, QuietZoneLeftCoef to 10, and export PNG with custom name.
// Tags: code16k, barcode, generation, aspectratio, quietzone, png, aspose.barcode, c#
using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code16K barcode with custom dimensions and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MyCode16K.png");

        // Initialize the barcode generator for Code16K symbology with sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, "SampleData"))
        {
            // Set the X-dimension (module width) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Configure the aspect ratio specific to Code16K.
            generator.Parameters.Barcode.Code16K.AspectRatio = 19;

            // Set quiet zone coefficients on both left and right sides.
            generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = 10;
            generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = 10;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}