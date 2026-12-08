// Title: Generate MaxiCode barcode and save as TIFF
// Description: Demonstrates creating a MaxiCode barcode with the data "MaxiCodeDemo" and saving it as a TIFF image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.MaxiCode. It shows setting specific MaxiCode parameters (Mode) and exporting the barcode to a common image format (TIFF). Developers working with shipping and logistics solutions often need to generate MaxiCode symbols for package tracking and require guidance on configuring and saving these barcodes.
// Prompt: Generate a MaxiCode barcode with data "MaxiCodeDemo" and save as TIFF.
// Tags: maxicode, barcode generation, tiff, aspnet, aspose.barcode, encode types, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a MaxiCode barcode and saving it as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a MaxiCode barcode with predefined data,
    /// configures its mode, and writes the result to a TIFF file in the current directory.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output TIFF file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeDemo.tiff");

        // Initialize the barcode generator for MaxiCode symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "MaxiCodeDemo"))
        {
            // Set the MaxiCode mode to Mode4, which is suitable for certain data capacities.
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode4;

            // Save the generated barcode image to the specified path in TIFF format.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"MaxiCode barcode saved to {outputPath}");
    }
}