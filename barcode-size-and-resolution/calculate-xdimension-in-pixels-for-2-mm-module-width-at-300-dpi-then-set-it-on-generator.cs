// Title: Calculate XDimension in Pixels for DataMatrix Barcode
// Description: Demonstrates how to compute the XDimension (module width) in pixels for a 2 mm module at 300 dpi and apply it to a DataMatrix barcode generator.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode resolution and module size using the BarcodeGenerator class. Developers often need to match physical print dimensions (e.g., millimeters) with pixel-based image output, especially for high‑resolution printing or scanning scenarios. The code shows conversion from millimeters to pixels, setting the Resolution and XDimension properties, and saving the result as a PNG image.
// Prompt: Calculate XDimension in Pixels for 2 mm module width at 300 dpi, then set it on generator.
// Tags: datamatrix, xdimension, resolution, barcode generation, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Generates a DataMatrix barcode with a specific module width (XDimension) calculated from millimeters to pixels.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Calculates XDimension in pixels for a 2 mm module at 300 dpi,
    /// configures the barcode generator, and saves the barcode as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the desired physical module width (2 mm) and target resolution (300 dpi).
        float millimeters = 2f;
        float dpi = 300f;

        // Convert the module width from millimeters to inches (1 inch = 25.4 mm).
        float inches = millimeters / 25.4f;

        // Calculate the module width in pixels using the resolution.
        float xDimensionPixels = inches * dpi;

        // Build the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Text to encode in the barcode.
        string codeText = "Sample";

        // Create a barcode generator for DataMatrix with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, codeText))
        {
            // Set the image resolution to match the DPI used for the XDimension calculation.
            generator.Parameters.Resolution = dpi;

            // Apply the calculated XDimension (module width) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = xDimensionPixels;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved and the calculated XDimension value.
        Console.WriteLine($"Barcode saved to: {outputPath}");
        Console.WriteLine($"Calculated XDimension (pixels): {xDimensionPixels}");
    }
}