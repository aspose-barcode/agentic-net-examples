// Title: Rotate Barcode Image and Save as PNG
// Description: Generates a Code128 barcode, rotates it 90 degrees, and saves the result as a PNG file.
// Category-Description: This example demonstrates Aspose.BarCode generation features, specifically how to apply a rotation to a barcode image using the RotationAngle property and then export it in PNG format. It showcases the BarcodeGenerator class, EncodeTypes enumeration, and BarCodeImageFormat options—common tasks for developers creating printable or display-ready barcodes with custom orientation.
// Prompt: Rotate the generated barcode by setting RotationAngle to 90 degrees, then save the rotated PNG image.
// Tags: barcode, rotation, png, code128, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates rotating a generated barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a Code128 barcode, rotates it 90 degrees, and writes the PNG file to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the system's temporary directory.
        string outputPath = Path.Combine(Path.GetTempPath(), "RotatedBarcode.png");

        // Ensure the target directory exists; create it if necessary.
        string directory = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Create a BarcodeGenerator for Code128 symbology with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Rotate the barcode image by 90 degrees.
            generator.Parameters.RotationAngle = 90f;

            // Save the rotated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}