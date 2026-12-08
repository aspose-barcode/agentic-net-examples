// Title: Set caption color to Purple for a UPC-A barcode using Aspose.BarCode
// Description: Demonstrates generating a UPC-A barcode image and applying a purple color to the top caption via Color.FromName.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to customize barcode appearance. It uses the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create barcodes, adjust caption visibility, text, and styling—common tasks for developers needing branded or readable barcodes in applications.
// Prompt: Use Color.FromName to set caption color to "Purple" for a UPC-A barcode.
// Tags: upc-a, barcode, caption, color, aspose.barcode, generation, png, csharp

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a UPC-A barcode, enables a top caption, sets its text color to purple,
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, customizes the caption,
    /// and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "upc_a.png";

        // Create a BarcodeGenerator for UPC-A symbology with the specified data.
        using (var generator = new BarcodeGenerator(EncodeTypes.UPCA, "012345678905"))
        {
            // Enable the caption that appears above the barcode.
            generator.Parameters.CaptionAbove.Visible = true;

            // Set the caption text.
            generator.Parameters.CaptionAbove.Text = "UPC-A Caption";

            // Apply a purple color to the caption text using Color.FromName.
            generator.Parameters.CaptionAbove.TextColor = Color.FromName("Purple");

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}