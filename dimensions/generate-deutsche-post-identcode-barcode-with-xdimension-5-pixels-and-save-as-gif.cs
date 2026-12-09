// Title: Generate Deutsche Post Identcode barcode with custom XDimension
// Description: Demonstrates creating a Deutsche Post Identcode barcode, setting its X-dimension to 5 pixels, and saving the result as a GIF image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DeutschePostIdentcode. It shows configuring barcode parameters such as XDimension and exporting to common image formats. Developers working with postal barcodes or needing custom sizing for printing can reference this pattern for similar symbologies.
// Prompt: Generate a Deutsche Post Identcode barcode with XDimension 5 pixels and save as GIF.
// Tags: deutschepostidentcode, generation, gif, barcodegenerator, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Deutsche Post Identcode barcode with a custom X-dimension and saving it as a GIF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and handles possible exceptions.
    /// </summary>
    static void Main()
    {
        // Sample numeric code for Deutsche Post Identcode
        string codeText = "1234567890123";

        // Determine the output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DeutschePostIdentcode.gif");

        try
        {
            // Initialize the barcode generator with the desired symbology and data
            using (var generator = new BarcodeGenerator(EncodeTypes.DeutschePostIdentcode, codeText))
            {
                // Configure the X-dimension (module width) to 5 pixels
                generator.Parameters.Barcode.XDimension.Pixels = 5f;

                // Render and save the barcode as a GIF image
                generator.Save(outputPath, BarCodeImageFormat.Gif);
            }

            // Inform the user that the barcode was created successfully
            Console.WriteLine($"Barcode generated and saved to: {outputPath}");
        }
        catch (BarCodeException ex)
        {
            // Handle errors specific to barcode generation
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
        catch (Exception ex)
        {
            // Handle any other unexpected errors
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}