// Title: Generate a GS1 Code128 barcode and save as PNG
// Description: Demonstrates creating a GS1 Code128 barcode with AI data "(01)12345678901231" and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator with EncodeTypes.GS1Code128. It illustrates typical tasks such as setting barcode dimensions and exporting to common image formats, which developers frequently need when integrating barcode creation into .NET applications.
// Prompt: Create a GS1 Code128 barcode with AI data "(01)12345678901231" and save as PNG.
// Tags: gs1code128, barcode generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Code128 barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDirectory);
        // Build the full path for the PNG file.
        string outputPath = Path.Combine(outputDirectory, "GS1Code128.png");

        // Create a BarcodeGenerator for GS1 Code128 with the specified AI data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1Code128, "(01)12345678901231"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}