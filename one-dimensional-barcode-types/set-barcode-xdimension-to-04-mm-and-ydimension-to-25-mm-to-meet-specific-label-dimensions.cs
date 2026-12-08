// Title: Set XDimension and Image Height for a Code128 Barcode
// Description: Demonstrates how to configure the X‑dimension (module width) to 0.4 mm and set the barcode image height to 25 mm using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode size parameters. It uses the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create a Code128 barcode suitable for label printing. Developers often need to adjust module width and image dimensions to meet specific label or packaging requirements, and this snippet shows the typical API usage for those scenarios.
// Prompt: Set barcode XDimension to 0.4 mm and YDimension to 25 mm to meet specific label dimensions.
// Tags: code128, xdimension, ydimension, imageheight, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a Code128 barcode with custom X‑dimension and image height,
/// then saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures barcode dimensions and writes the image to a temporary file.
    /// </summary>
    static void Main()
    {
        try
        {
            // Determine a temporary file path for the output PNG image.
            string outputPath = Path.Combine(Path.GetTempPath(), "barcode.png");

            // Initialize the barcode generator with Code128 symbology and sample data.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
            {
                // Set the X dimension (module width) to 0.4 mm.
                generator.Parameters.Barcode.XDimension.Millimeters = 0.4f;

                // The Y dimension is controlled via image height; set it to 25 mm.
                generator.Parameters.ImageHeight.Millimeters = 25f;

                // Save the generated barcode as a PNG file at the specified location.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user where the barcode image was saved.
            Console.WriteLine($"Barcode generated at: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}