// Title: Generate Code128 barcode PNG with custom X-dimension and resolution
// Description: Demonstrates how to configure the X-dimension in millimeters and set image resolution before saving a Code128 barcode as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to create barcodes. Typical scenarios include producing barcodes for packaging, inventory tracking, and point‑of‑sale systems where precise sizing and image quality are required. Developers often need to adjust module size (XDimension) and output resolution to meet printing standards.
// Prompt: Configure XDimension.Millimeters to 2, set Parameters.Resolution to 350 dpi, produce PNG barcode image.
// Tags: code128, barcode, generation, png, xdimension, resolution, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode image with custom X-dimension and resolution settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a barcode, configures its dimensions and resolution, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "barcode.png");

        try
        {
            // Initialize the barcode generator with Code128 symbology and the desired data.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
            {
                // Set the X-dimension (module width) to 2 millimeters.
                generator.Parameters.Barcode.XDimension.Millimeters = 2f;

                // Set the image resolution to 350 dots per inch.
                generator.Parameters.Resolution = 350f;

                // Save the generated barcode as a PNG image to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode image has been saved successfully.
            Console.WriteLine($"Barcode image saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}