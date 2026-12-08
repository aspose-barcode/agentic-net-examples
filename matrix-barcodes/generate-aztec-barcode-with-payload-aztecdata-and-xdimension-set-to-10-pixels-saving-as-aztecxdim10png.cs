// Title: Generate Aztec barcode with custom XDimension
// Description: This example creates an Aztec barcode with the text "AztecData", sets the X‑dimension to 10 pixels, and saves it as a PNG file.
// Category-Description: Demonstrates barcode generation using Aspose.BarCode, focusing on the Aztec symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to configure barcode parameters such as XDimension and to export the result as an image. Developers commonly use these APIs to embed machine‑readable data in documents, packaging, or product labels.
// Prompt: Generate an Aztec barcode with payload "AztecData" and XDimension set to 10 pixels, saving as AztecXDim10.png.
// Tags: aztec, barcode, generation, png, xdimension, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating an Aztec barcode with a specific X‑dimension and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures its X‑dimension, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AztecXDim10.png");

        // Initialize the barcode generator for Aztec symbology with the desired payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "AztecData"))
        {
            // Set the X‑dimension (module width) to 10 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}