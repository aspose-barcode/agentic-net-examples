// Title: Generate Code16K Barcode and Save as PNG
// Description: Demonstrates how to create a Code16K barcode with a custom payload, adjust the X-dimension, and export the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and image export APIs. Developers commonly generate barcodes for labeling, inventory, and tracking, needing to configure visual parameters like X-dimension and save the output in various image formats. The snippet illustrates typical steps for creating, customizing, and persisting a barcode image using Aspose.BarCode.
/// Prompt: Instantiate BarcodeGenerator for Code16K, set payload "XYZ", configure XDimension.Pixels 3, then save PNG image.
// Tags: code16k, barcode, generation, png, aspose.barcode, xdimension, image-output

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code16K barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a BarcodeGenerator, configures X‑dimension, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated barcode image.
        string outputPath = "Code16K.png";

        // Initialize the barcode generator with the Code16K symbology and the payload "XYZ".
        using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, "XYZ"))
        {
            // Set the X-dimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output a confirmation message indicating where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}