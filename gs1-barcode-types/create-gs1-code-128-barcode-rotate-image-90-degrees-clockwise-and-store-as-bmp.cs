// Title: Generate and Rotate GS1 Code 128 Barcode to BMP
// Description: Demonstrates creating a GS1 Code 128 barcode, rotating the image 90° clockwise, and saving it as a BMP file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.GS1Code128, apply image rotation via Parameters.RotationAngle, and export the result using BarCodeImageFormat. Typical use cases include producing GS1-compliant barcodes for retail labeling, applying orientation adjustments for printing workflows, and saving in bitmap format for legacy systems. Developers often need quick snippets that illustrate barcode creation, transformation, and file output using Aspose.BarCode APIs.
// Prompt: Create a GS1 Code 128 barcode, rotate the image 90 degrees clockwise, and store as BMP.
// Tags: gs1, code128, barcode, rotation, bmp, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Code 128 barcode, rotates it, and saves it as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output BMP file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1code128.bmp");

        // Create a BarcodeGenerator for GS1 Code 128 with the required data string.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1Code128, "(01)12345678901231"))
        {
            // Rotate the generated barcode image 90 degrees clockwise.
            generator.Parameters.RotationAngle = 90f;

            // Save the rotated barcode as a BMP file.
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}