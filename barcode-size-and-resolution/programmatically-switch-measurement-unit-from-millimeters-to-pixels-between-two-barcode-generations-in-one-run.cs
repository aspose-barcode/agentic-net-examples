// Title: Switch measurement unit from millimeters to pixels in barcode generation
// Description: Demonstrates how to change the X-dimension measurement unit between millimeters and pixels when generating barcodes with Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure measurement units for barcode dimensions. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce barcodes with different unit settings. Developers often need to switch between physical units (mm) and screen units (pixels) for precise sizing in print and digital media.
// Prompt: Programmatically switch measurement unit from Millimeters to Pixels between two barcode generations in one run.
// Tags: barcode symbology, measurement unit, code128, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates two Code128 barcodes, first using millimeters and then pixels for the X-dimension,
/// and saves them as PNG files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates an output folder, generates barcodes with different
    /// measurement units, and writes the file paths to the console.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the output images
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeUnitSwitch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define file paths for the two barcode images
        string mmPath = Path.Combine(outputDir, "barcode_mm.png");
        string pxPath = Path.Combine(outputDir, "barcode_px.png");

        // Initialize the barcode generator with Code128 symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set X-dimension measurement unit to millimeters (2 mm per module)
            generator.Parameters.Barcode.XDimension.Millimeters = 2f;
            // Save the first barcode using millimeter units
            generator.Save(mmPath, BarCodeImageFormat.Png);

            // Switch X-dimension measurement unit to pixels (3 pixels per module)
            generator.Parameters.Barcode.XDimension.Pixels = 3f;
            // Save the second barcode using pixel units
            generator.Save(pxPath, BarCodeImageFormat.Png);
        }

        // Output the locations of the generated barcode images
        Console.WriteLine("Barcodes generated:");
        Console.WriteLine(mmPath);
        Console.WriteLine(pxPath);
    }
}