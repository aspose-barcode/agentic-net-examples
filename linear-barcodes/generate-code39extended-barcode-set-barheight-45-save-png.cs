// Title: Generate Code39Extended Barcode and Save as PNG
// Description: Demonstrates creating a Code39Extended barcode with a custom bar height and saving it as a PNG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It shows how to select a symbology via EncodeTypes, configure barcode parameters such as bar height, and export the result to an image file. Developers commonly use these APIs to embed machine‑readable data in applications, reports, or packaging.
// Prompt: Generate a Code39Extended barcode, set BarHeight 45, save PNG.
// Tags: code39extended, barcode, generation, png, aspose.barcode, barheight, encodetypes

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code39Extended barcode, sets a custom bar height,
/// and saves the barcode as a PNG image file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the symbology name we want to use.
        string symbologyName = "Code39Extended";

        // Retrieve the corresponding EncodeTypes field via reflection.
        FieldInfo field = typeof(EncodeTypes).GetField(symbologyName);
        if (field == null)
        {
            // Inform the user if the requested symbology is not available in the current library version.
            Console.WriteLine($"Symbology '{symbologyName}' is not supported by the current Aspose.BarCode version.");
            return;
        }

        // Cast the reflected value to BaseEncodeType for use with BarcodeGenerator.
        BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

        // Text to encode in the barcode.
        string codeText = "ASPOSE";

        // Determine the full path for the output PNG file.
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "Code39Extended.png");

        // Create the barcode generator, configure parameters, and save the image.
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Set the bar height to 45 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 45f;

            // Save the generated barcode as a PNG file.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputFile}");
    }
}