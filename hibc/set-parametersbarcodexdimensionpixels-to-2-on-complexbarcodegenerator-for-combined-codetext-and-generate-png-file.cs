// Title: Generate MaxiCode barcode with custom XDimension and save as PNG
// Description: Demonstrates how to create a MaxiCode (Mode 2) barcode using Aspose.BarCode, set the XDimension to 2 pixels, and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of ComplexBarcodeGenerator together with MaxiCodeCodetextMode2 to produce combined codetext barcodes. Typical use cases include logistics and shipping where MaxiCode is required. Developers often need to adjust rendering parameters such as XDimension to control barcode size and then export the result in common image formats like PNG.
// Prompt: Set Parameters.Barcode.XDimension.Pixels to 2 on ComplexBarcodeGenerator for combined codetext and generate PNG file.
// Tags: maxicode, barcode, xdimension, png, aspose.barcode, complexbarcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a MaxiCode barcode, customizes its XDimension, and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputFile = Path.Combine(Directory.GetCurrentDirectory(), "maxicode.png");

        try
        {
            // Prepare a MaxiCode codetext in Mode 2 with sample data.
            var maxiCodeData = new MaxiCodeCodetextMode2
            {
                PostalCode = "123456789",
                CountryCode = 56,
                ServiceCategory = 999
            };

            // Initialize the ComplexBarcodeGenerator with the prepared codetext.
            using (var generator = new ComplexBarcodeGenerator(maxiCodeData))
            {
                // Adjust the XDimension to 2 pixels to control barcode module size.
                generator.Parameters.Barcode.XDimension.Pixels = 2;

                // Render and save the barcode as a PNG file.
                generator.Save(outputFile, BarCodeImageFormat.Png);
            }

            // Inform the user about the successful save operation.
            Console.WriteLine($"Barcode saved to: {outputFile}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation or saving.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}