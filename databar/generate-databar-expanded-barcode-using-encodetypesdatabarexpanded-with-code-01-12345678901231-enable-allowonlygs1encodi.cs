// Title: Generate DataBar Expanded barcode and save as PNG
// Description: Demonstrates how to create a GS1‑compliant DataBar Expanded barcode using Aspose.BarCode and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.DatabarExpanded. It shows how to configure GS1 encoding options via the DataBar parameters and export the result to a common image format. Developers working with product identification, retail scanning, or inventory systems often need to generate DataBar Expanded symbols programmatically.
// Prompt: Generate DataBar Expanded barcode using EncodeTypes.DatabarExpanded with code "(01)12345678901231", enable AllowOnlyGS1Encoding, save PNG.
// Tags: databar expanded, barcode generation, png output, aspose.barcode, gs1 encoding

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
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DatabarExpanded.png");

        // Create a BarcodeGenerator for the DataBar Expanded symbology with the specified GS1 data.
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarExpanded, "(01)12345678901231"))
        {
            // Enable GS1-only encoding for the DataBar parameters.
            generator.Parameters.Barcode.DataBar.AllowOnlyGS1Encoding = true;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}