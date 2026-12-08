// Title: Generate Code16K Barcode with Custom Aspect Ratio and Save as PNG
// Description: Demonstrates creating a Code16K barcode, setting its aspect ratio to 15, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as X‑dimension and aspect ratio for the Code16K symbology. It shows the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, which are commonly employed when developers need to produce high‑density linear barcodes for labeling, inventory, or packaging applications.
// Prompt: Create a Code16K barcode, adjust Code16K.AspectRatio to 15, and save the result in PNG format.
// Tags: code16k, barcode, aspectratio, png, generation, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a Code16K barcode with a custom aspect ratio and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates the barcode, configures parameters, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);
        // Build the full file path for the PNG image
        string outputPath = Path.Combine(outputDir, "Code16K_AspectRatio15.png");

        // Initialize the barcode generator with Code16K symbology and the desired text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
        {
            // Set the X-dimension (module width) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            // Adjust the aspect ratio of the Code16K barcode to 15
            generator.Parameters.Barcode.Code16K.AspectRatio = 15f;
            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine("Barcode saved to " + outputPath);
    }
}