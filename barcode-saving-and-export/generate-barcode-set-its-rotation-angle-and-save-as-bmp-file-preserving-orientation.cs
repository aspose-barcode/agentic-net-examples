// Title: Generate Rotated Code128 Barcode and Save as BMP
// Description: This example creates a Code128 barcode, rotates it 90 degrees, and saves the image as a BMP file while preserving orientation.
// Category-Description: Demonstrates Aspose.BarCode generation features such as setting rotation angles and exporting to bitmap formats. The example uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to illustrate common tasks like barcode creation, orientation adjustment, and file output—typical operations developers perform when integrating barcode imaging into .NET applications.
// Prompt: Generate a barcode, set its rotation angle, and save as a BMP file preserving orientation.
// Tags: code128, rotation, bmp, barcode generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a rotated Code128 barcode and saving it as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the output directory, generates the rotated barcode, and saves it.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting BMP file
        string outputPath = Path.Combine(outputDir, "RotatedBarcode.bmp");

        // Generate a Code128 barcode with the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Apply a 90-degree clockwise rotation to the barcode image
            generator.Parameters.RotationAngle = 90f;

            // Save the rotated barcode as a BMP file, preserving its orientation
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}