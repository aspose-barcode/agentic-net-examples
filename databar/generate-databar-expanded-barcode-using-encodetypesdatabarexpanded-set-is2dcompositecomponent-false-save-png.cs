// Title: Generate DataBar Expanded Barcode and Save as PNG
// Description: Demonstrates how to create a DataBar Expanded barcode using Aspose.BarCode, configure it as a non‑composite component, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include product labeling, inventory tracking, and retail applications where DataBar Expanded symbology is required. Developers often need to customize barcode parameters and export the image in common formats such as PNG.
// Prompt: Generate DataBar Expanded barcode using EncodeTypes.DatabarExpanded, set Is2DCompositeComponent false, save PNG.
// Tags: databar, expanded, barcode, generation, png, aspose.barcode, encode types, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DataBar Expanded barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working folder.
        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDirectory);

        // Build the full path for the PNG file to be saved.
        string outputPath = Path.Combine(outputDirectory, "DatabarExpanded.png");

        // Initialize the barcode generator with the DataBar Expanded symbology and sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DatabarExpanded, "(01)12345678901231"))
        {
            // Configure the barcode as a non‑composite 2D component.
            generator.Parameters.Barcode.DataBar.Is2DCompositeComponent = false;

            // Save the generated barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}