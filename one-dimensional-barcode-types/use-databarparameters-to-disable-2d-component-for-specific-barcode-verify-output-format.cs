// Title: Disable 2D Component in DataBar Expanded Barcode and Verify PNG Output
// Description: Demonstrates how to generate a DataBar Expanded barcode with the 2‑D composite component turned off, then checks that the resulting image is saved as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DataBar symbologies. It shows how to configure DataBarParameters, such as disabling the 2D composite component, and how to save the barcode using the BarcodeGenerator class. Developers often need to customize barcode appearance for specific standards and verify output formats, making this pattern useful for automated barcode creation pipelines.
// Prompt: Use DataBarParameters to disable 2D component for specific barcode, verify output format.
// Tags: databar, disable-2d-component, png, barcodegenerator, parameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates disabling the 2D composite component of a DataBar Expanded barcode and verifying the PNG output.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the output files
        string outputDir = Path.Combine(Path.GetTempPath(), "DataBarDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the full path for the generated PNG file
        string filePath = Path.Combine(outputDir, "Databar2DComponentDisabled.png");

        // Generate a DataBar Expanded barcode with the 2D composite component disabled
        using (var generator = new BarcodeGenerator(EncodeTypes.DatabarExpanded, "(01)12345678901231"))
        {
            // Set the X-dimension (module width) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Disable the 2D composite component of the DataBar barcode
            generator.Parameters.Barcode.DataBar.Is2DCompositeComponent = false;

            // Save the barcode image as PNG
            generator.Save(filePath, BarCodeImageFormat.Png);
        }

        // Verify that the file exists and has a .png extension (case‑insensitive)
        if (File.Exists(filePath) && Path.GetExtension(filePath).Equals(".png", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Barcode generated successfully.");
            Console.WriteLine($"File path: {filePath}");
        }
        else
        {
            Console.WriteLine("Failed to generate barcode or unexpected file format.");
        }
    }
}