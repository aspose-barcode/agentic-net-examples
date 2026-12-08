// Title: Rotate barcode 180 degrees and save as PNG
// Description: Demonstrates rotating a Code128 barcode by 180 degrees using Aspose.BarCode and exporting it to a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating how to configure barcode appearance with the RotationAngle property and save the result in a specific image format. It uses the BarcodeGenerator class and BarCodeImageFormat enumeration, common tasks for developers who need to create customized barcode images for reports, labels, or web content.
// Prompt: Rotate barcode 180 degrees using RotationAngle, and export the image to PNG format.
// Tags: barcode, rotation, png, code128, aspose.barcode, image generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates rotating a barcode 180 degrees and saving it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a Code128 barcode, rotates it, and writes the PNG file to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the system's temporary directory
        string outputPath = Path.Combine(Path.GetTempPath(), "RotatedBarcode.png");
        string directory = Path.GetDirectoryName(outputPath);

        // Ensure the target directory exists
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Create a barcode generator for Code128 symbology with the value "ASPOSE"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Rotate the barcode image by 180 degrees
            generator.Parameters.RotationAngle = 180f;

            // Save the rotated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}