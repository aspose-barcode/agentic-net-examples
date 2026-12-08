// Title: Generate Australia Post Barcode and Save as PNG
// Description: Creates an Australia Post barcode with specific dimensions and saves it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.AustraliaPost. Developers commonly need to create postal barcodes, adjust visual parameters such as XDimension and BarHeight, and export the result to common image formats like PNG. The snippet demonstrates typical steps: initializing the generator, configuring barcode parameters, and saving the image.
// Prompt: Generate an Australia Post barcode with XDimension.Pixels 3, BarHeight.Pixels 150, and export PNG file.
// Tags: barcode, australia post, generation, png, aspose.barcode, xdimension, barheight

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Australia Post barcode and exporting it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures dimensions, and saves the image.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AustraliaPost.png");

        try
        {
            // Initialize the barcode generator with the Australia Post symbology and sample data.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "1101234567"))
            {
                // Set the X dimension (module width) to 3 pixels.
                generator.Parameters.Barcode.XDimension.Pixels = 3;

                // Set the bar height to 150 pixels.
                generator.Parameters.Barcode.BarHeight.Pixels = 150;

                // Save the generated barcode as a PNG image to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode was saved successfully.
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation or saving.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}