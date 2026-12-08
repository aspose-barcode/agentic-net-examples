// Title: Generate MaxiCode barcode with Mode6 and save as PNG
// Description: Demonstrates how to create a MaxiCode barcode using Mode6 and save the resulting image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.MaxiCode. It shows how to configure MaxiCodeParameters, specifically setting the Mode property, and how to export the barcode to a common image format. Developers working with shipping, logistics, or inventory systems often need to generate MaxiCode symbols programmatically for labeling and tracking purposes.
// Prompt: Set MaxiCodeParameters.Mode to Mode6 and generate the barcode image, saving it as PNG.
// Tags: maxicode, barcode generation, png, aspose.barcode, mode6, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a MaxiCode barcode in Mode6 and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "maxicode_mode6.png");

        // Create a BarcodeGenerator for MaxiCode with sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample MaxiCode"))
        {
            // Set the MaxiCode mode to Mode6 as required.
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode6;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }
}