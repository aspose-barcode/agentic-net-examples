// Title: Generate Codabar barcode with custom XDimension and save as BMP
// Description: This example creates a Codabar barcode, sets the X-dimension to 4 pixels, and saves the image as a BMP file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. It covers setting barcode parameters such as XDimension, selecting the Codabar symbology via EncodeTypes, and exporting the result with BarCodeImageFormat. Typical use cases include creating machine‑readable labels for inventory, shipping, or point‑of‑sale systems where developers need precise control over barcode size and output format.
// Prompt: Generate a Codabar barcode with XDimension 4 pixels and save as BMP.
// Tags: codabar, barcode generation, xdimension, bmp, aspose.barcode, aspose.drawing, image export

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Codabar barcode, configures its X‑dimension,
/// and saves the result as a BMP image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated BMP image.
        string outputPath = "codabar.bmp";

        // Create a BarcodeGenerator for the Codabar symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "A123456B"))
        {
            // Set the X‑dimension (module width) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode image to the specified path in BMP format.
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user that the barcode has been saved.
        Console.WriteLine($"Codabar barcode saved to {outputPath}");
    }
}