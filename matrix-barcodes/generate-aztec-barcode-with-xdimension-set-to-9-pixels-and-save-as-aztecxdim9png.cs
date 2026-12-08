// Title: Generate Aztec barcode with custom XDimension and save as PNG
// Description: This example creates an Aztec barcode, sets the XDimension to 9 pixels, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. Shows how to configure barcode parameters such as XDimension for Aztec symbology and export the result to common image formats. Useful for developers needing to programmatically create high‑density 2‑D barcodes for labeling, tracking, or mobile scanning applications.
// Prompt: Generate an Aztec barcode with XDimension set to 9 pixels and save as AztecXDim9.png.
// Tags: aztec, barcode generation, png, xdimension, aspose.barcode, aspose.barcode.generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Aztec barcode with a specific XDimension
/// and saves it as a PNG image file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AztecXDim9.png");

        // Initialize the barcode generator for Aztec symbology with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "Sample"))
        {
            // Set the XDimension (module width) to 9 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 9;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}