// Title: Generate Code16K Barcode with Varying Aspect Ratios
// Description: Demonstrates creating a Code16K barcode, adjusting its aspect ratio, and saving each version as PNG files.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.Code16K. It illustrates typical use cases such as customizing barcode parameters (e.g., XDimension, AspectRatio) and exporting the result to image formats. Developers working with barcode creation, especially those needing fine‑tuned visual properties, can reference this pattern for quick implementation.
// Prompt: Instantiate a single BarcodeGenerator, generate a Code16K barcode, change AspectRatio, and save each version as PNG.
// Tags: code16k, barcode, aspectratio, png, generation, aspose.barcode, encode-types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates Code16K barcodes with different aspect ratios and saves them as PNG images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates output directory, configures the barcode generator,
    /// adjusts aspect ratios, and saves the resulting images.
    /// </summary>
    static void Main()
    {
        // Determine and create the output folder relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);

        // Text to encode in the barcode.
        string codeText = "Aspose.Barcode";

        // Initialize a single BarcodeGenerator for Code16K symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, codeText))
        {
            // Set the X-dimension (module width) to 2 pixels for better visibility.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // ---- First barcode: Aspect ratio 10 ----
            generator.Parameters.Barcode.Code16K.AspectRatio = 10f;
            string path10 = Path.Combine(outputDir, "Code16KAspectRatio10.png");
            generator.Save(path10, BarCodeImageFormat.Png);

            // ---- Second barcode: Aspect ratio 20 ----
            generator.Parameters.Barcode.Code16K.AspectRatio = 20f;
            string path20 = Path.Combine(outputDir, "Code16KAspectRatio20.png");
            generator.Save(path20, BarCodeImageFormat.Png);
        }

        // Inform the user where the images have been saved.
        Console.WriteLine("Barcode images generated in: " + outputDir);
    }
}