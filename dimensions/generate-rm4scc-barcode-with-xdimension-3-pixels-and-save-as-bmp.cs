// Title: Generate RM4SCC barcode and save as BMP
// Description: Demonstrates creating an RM4SCC barcode with a 3‑pixel X‑dimension and saving it as a BMP image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as XDimension and export the result using the BarcodeGenerator class. Typical use cases include generating shipping or inventory barcodes in RM4SCC format for printing or digital storage. Developers often need to customize size, format, and symbology when integrating barcode creation into .NET applications.
// Prompt: Generate an RM4SCC barcode with XDimension 3 pixels and save as BMP.
// Tags: rm4scc, barcode generation, xdimension, bmp, aspose.barcode, csharp

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an RM4SCC barcode with a specific X-dimension
/// and saves it as a BMP image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Output file name for the generated barcode image.
        const string outputFile = "RM4SCC_Bmp.bmp";

        // Initialize the barcode generator with RM4SCC symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.RM4SCC, "123456ASPOSE"))
        {
            // Set the X-dimension (module width) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3;

            // Save the generated barcode as a BMP image.
            generator.Save(outputFile, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputFile}");
    }
}