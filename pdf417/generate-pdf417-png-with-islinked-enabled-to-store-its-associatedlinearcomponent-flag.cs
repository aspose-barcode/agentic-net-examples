// Title: Generate PDF417 barcode with linked flag as PNG
// Description: Demonstrates creating a PDF417 barcode, enabling the IsLinked property, and saving it as a PNG image. Useful for embedding the associated linear component flag in the barcode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure PDF417 symbology settings such as X‑Dimension and the IsLinked flag. Developers working with barcode creation often need to customize symbology parameters and export the result to common image formats like PNG. The example uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, typical for generating barcodes in .NET applications.
// Prompt: Generate a PDF417 PNG with IsLinked enabled to store its associated-linear-component flag.
// Tags: pdf417, barcode generation, islinked, png, aspnet, aspose.barcode, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a PDF417 barcode with the IsLinked flag enabled and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters, and writes the image to a temporary location.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the system temporary directory
        string outputPath = Path.Combine(Path.GetTempPath(), "Pdf417IsLinked.png");

        // Initialize the barcode generator for PDF417 symbology with the desired text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Aspose"))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Enable the IsLinked flag to store the associated linear component information
            generator.Parameters.Barcode.Pdf417.IsLinked = true;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the PNG file was saved
        Console.WriteLine($"PDF417 barcode with IsLinked saved to: {outputPath}");
    }
}