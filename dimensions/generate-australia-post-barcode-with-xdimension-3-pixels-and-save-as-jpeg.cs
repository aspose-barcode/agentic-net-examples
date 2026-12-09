// Title: Generate Australia Post barcode with custom X-dimension
// Description: Demonstrates creating an Australia Post barcode, setting the X‑dimension to 3 pixels, and saving the result as a JPEG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension and output format using the BarcodeGenerator class. Typical use cases include generating shipping labels, postal barcodes, and other machine‑readable codes for integration with logistics systems. Developers often need to customize size, symbology, and image format when automating barcode creation.
// Prompt: Generate an Australia Post barcode with XDimension 3 pixels and save as JPEG.
// Tags: australia post, barcode, generation, xdimension, jpeg, aspnet, aspnetcore, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Australia Post barcode with a custom X‑dimension and saving it as a JPEG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its size, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output JPEG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AustraliaPostBarcode.jpg");

        // Define the barcode content: FCC 11 + 8‑digit sorting code, no customer info
        string codeText = "1101234567";

        // Initialize the barcode generator with Australia Post symbology and the specified text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, codeText))
        {
            // Set the X‑dimension (module width) to 3 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated barcode as a JPEG image to the output path
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Australia Post barcode saved to: {outputPath}");
    }
}