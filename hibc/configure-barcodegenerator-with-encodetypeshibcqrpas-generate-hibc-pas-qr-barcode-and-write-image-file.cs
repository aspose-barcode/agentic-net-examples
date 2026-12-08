// Title: Generate HIBC PAS QR Barcode and Save as PNG
// Description: Demonstrates configuring Aspose.BarCode's BarcodeGenerator for the HIBC PAS QR symbology and saving the resulting image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to create barcodes using the EncodeTypes.HIBCQRPAS symbology. It showcases the use of BarcodeGenerator, BarCodeImageFormat, and file I/O to produce PNG images, a common requirement for developers needing HIBC PAS QR codes in labeling and packaging applications.
// Prompt: Configure BarcodeGenerator with EncodeTypes.HIBCQRPAS, generate the HIBC PAS QR barcode, and write the image file.
// Tags: hibc, qr, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a HIBC PAS QR barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HIBCQRPAS.png");

        // Create a BarcodeGenerator for the HIBC PAS QR symbology with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.HIBCQRPAS, "123456789"))
        {
            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}