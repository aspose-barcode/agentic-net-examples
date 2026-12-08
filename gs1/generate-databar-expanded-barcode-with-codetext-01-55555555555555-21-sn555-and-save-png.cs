// Title: Generate DataBar Expanded barcode and save as PNG
// Description: This example creates a DataBar Expanded barcode with a specific GS1 application identifier string and saves it as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for GS1 DataBar Expanded symbology. Shows how to configure the BarcodeGenerator, set visual parameters such as X‑dimension, and export the result to a PNG file. Useful for developers needing to embed product identifiers or serial numbers in high‑density barcodes.
// Prompt: Generate DataBar Expanded barcode with CodeText "(01)55555555555555(21)SN555" and save PNG.
// Tags: databar, expanded, barcode, generation, png, aspose.barcode, aspose.barcode.generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataBar Expanded barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarExpanded.png");

        // Create a BarcodeGenerator for the DataBar Expanded symbology with the required GS1 code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarExpanded, "(01)55555555555555(21)SN555"))
        {
            // Adjust the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}