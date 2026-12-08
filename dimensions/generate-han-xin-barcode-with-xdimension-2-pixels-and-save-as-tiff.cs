// Title: Generate Han Xin barcode with custom XDimension and save as TIFF
// Description: Demonstrates creating a Han Xin barcode, setting its X-dimension to 2 pixels, and saving the result as a TIFF image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.HanXin. It shows configuring barcode parameters such as XDimension and exporting the barcode to a TIFF image. Developers working with barcode creation, custom sizing, and image output can reference this pattern for similar tasks.
// Prompt: Generate a Han Xin barcode with XDimension 2 pixels and save as TIFF.
// Tags: hanxin, barcode, generation, xdimension, tiff, aspose.barcode, image-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Han Xin barcode with a 2‑pixel X‑dimension and saving it as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its dimensions, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main(string[] args)
    {
        // Determine the full path for the output TIFF file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HanXin.tiff");

        // Initialize the barcode generator with Han Xin symbology and the desired data string.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, "Sample123"))
        {
            // Set the X-dimension (module width) to 2 points (approximately 2 pixels).
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Save the generated barcode image as a TIFF file.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Output the location of the saved barcode image to the console.
        Console.WriteLine($"Han Xin barcode saved to: {outputPath}");
    }
}