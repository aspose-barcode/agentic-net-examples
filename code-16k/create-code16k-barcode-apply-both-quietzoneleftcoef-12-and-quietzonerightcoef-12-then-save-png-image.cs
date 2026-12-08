// Title: Create Code16K barcode with custom quiet zones and save as PNG
// Description: Demonstrates generating a Code16K barcode, setting both left and right quiet zone coefficients to 12, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as X-dimension and quiet zone coefficients using the BarcodeGenerator class. Typical use cases include creating high-density Code16K barcodes for inventory or tracking systems where precise quiet zone control is required. Developers often need to adjust these settings to meet scanner specifications or layout constraints.
// Prompt: Create a Code16K barcode, apply both QuietZoneLeftCoef 12 and QuietZoneRightCoef 12, then save PNG image.
// Tags: code16k, quietzone, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a Code16K barcode with custom quiet zone coefficients and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Generates the barcode, configures its parameters, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Code16K_QuietZone12.png");

        // Initialize the barcode generator for Code16K symbology with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
        {
            // Set the X-dimension (module width) to 2 pixels for better visual clarity.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Apply custom quiet zone coefficients: 12 units on both left and right sides.
            generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = 12;
            generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = 12;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}