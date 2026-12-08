// Title: Generate MaxiCode Barcode and Save as PNG
// Description: Demonstrates creating a MaxiCode barcode using Aspose.BarCode, setting its type, customizing module size, and saving the image to a local file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes to produce various symbologies. Typical use cases include product labeling, shipping, and inventory tracking where MaxiCode is required. Developers often need to configure barcode parameters, choose output formats, and persist the generated images.
// Prompt: Set BarcodeGenerator.BarcodeType to EncodeTypes.MaxiCode, provide sample data, and store the generated barcode image locally.
// Tags: maxicode, barcode generation, image output, png, aspose.barcode, encode types, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a MaxiCode barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a BarcodeGenerator, configures it for MaxiCode,
    /// adjusts the module size, and writes the resulting image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "maxicode.png");

        try
        {
            // Initialize the generator with the desired symbology (MaxiCode) and sample data.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample MaxiCode"))
            {
                // Explicitly set the barcode type (redundant but clarifies intent).
                generator.BarcodeType = EncodeTypes.MaxiCode;

                // Optional: increase the module (dot) size for better readability.
                generator.Parameters.Barcode.XDimension.Pixels = 10f;

                // Save the generated barcode as a PNG image to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image has been saved.
            Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation or file saving.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}