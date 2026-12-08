// Title: Generate Code128 barcode with red color and save as JPEG
// Description: Demonstrates creating a Code128 barcode, setting its bar color to red, and exporting the image as a JPEG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class to configure barcode appearance and save it in a specific image format. Typical use cases include creating custom-colored barcodes for product labeling, inventory systems, or marketing materials. Developers often need to adjust visual parameters such as bar color and export formats using the Parameters.Barcode and Save methods.
// Prompt: Generate a barcode, assign BarcodeParameters.BarColor to Color.Red, and export JPEG.
// Tags: code128, barcode generation, barcolor, jpeg, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode with a red bar color and saving it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, generates the barcode, and saves it.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting JPEG file
        string outputPath = Path.Combine(outputDir, "barcode.jpg");

        // Initialize the barcode generator with Code128 symbology and the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456789"))
        {
            // Set the bar color to red
            generator.Parameters.Barcode.BarColor = Color.Red;

            // Save the barcode image as JPEG
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}