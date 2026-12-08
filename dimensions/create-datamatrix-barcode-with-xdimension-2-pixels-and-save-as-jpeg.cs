// Title: Generate DataMatrix barcode with custom XDimension and save as JPEG
// Description: This example creates a DataMatrix barcode, sets the X-dimension to 2 pixels, and saves the image as a JPEG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.DataMatrix. Typical scenarios include creating machine‑readable labels, packaging marks, or inventory tags where precise module size (XDimension) is required. Developers often adjust XDimension to control barcode density and then export to common image formats such as JPEG for web or print use.
// Prompt: Create a DataMatrix barcode with XDimension 2 pixels and save as JPEG.
// Tags: datamatrix, barcode, generation, xdimension, jpeg, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataMatrix barcode with a specific XDimension
/// and saves it as a JPEG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output JPEG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix.jpg");

        // Create a BarcodeGenerator for DataMatrix symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ASPOSE"))
        {
            // Set the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode image as a JPEG file.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}