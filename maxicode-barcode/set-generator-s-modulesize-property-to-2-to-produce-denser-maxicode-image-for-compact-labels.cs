// Title: Generate a dense MaxiCode barcode with custom module size
// Description: Demonstrates how to create a MaxiCode barcode and set its module size to produce a denser image suitable for compact labels.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and XDimension settings. Developers often need to adjust module size to control barcode density for various printing requirements, such as small labels or high‑resolution outputs. The snippet shows typical steps: initializing the generator, configuring parameters, and saving the image.
// Prompt: Set the generator's ModuleSize property to 2 to produce a denser MaxiCode image for compact labels.
// Tags: maxicode, barcode, generation, module size, density, png, aspnet.barcode, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a MaxiCode barcode with a custom module size for higher density.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a MaxiCode barcode, sets the XDimension to 2 points, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the text to encode in the MaxiCode barcode.
        string codeText = "Sample MaxiCode";

        // Determine the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "maxicode.png");

        // Initialize the barcode generator for MaxiCode with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codeText))
        {
            // Configure the module size (XDimension) to 2 points for a denser barcode image.
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Save the generated barcode image in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }
}