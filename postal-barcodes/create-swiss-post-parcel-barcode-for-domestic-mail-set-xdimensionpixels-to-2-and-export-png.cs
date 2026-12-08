// Title: Create Swiss Post Parcel barcode for domestic mail and export as PNG
// Description: Demonstrates generating a Swiss Post Parcel barcode for domestic mail using Aspose.BarCode, setting the X-dimension to 2 pixels, and saving the image as PNG.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension and BarHeight for specific symbologies. It shows the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, which are commonly used by developers to create and export barcodes in various formats for printing, labeling, and integration into applications.
// Prompt: Create a Swiss Post Parcel barcode for Domestic Mail, set XDimension.Pixels to 2, and export PNG.
// Tags: swisspostparcel, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates creating a Swiss Post Parcel barcode for domestic mail and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures dimensions, and saves the image.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostDomesticMail.png");

        // Initialize the barcode generator with the Swiss Post Parcel symbology and the required data string.
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "98.34.123456.12345678"))
        {
            // Set the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Optionally set the bar height to 40 pixels for better visibility.
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;

            // Save the generated barcode image as a PNG file to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}