// Title: Generate GS1 Data Matrix barcode and save as JPEG
// Description: Demonstrates creating a GS1 Data Matrix barcode with AI data "(01)11111111111113" and saving it as a JPEG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.GS1DataMatrix. Typical use cases include encoding GS1 Application Identifiers for product identification and saving the result in common image formats. Developers often need to configure barcode parameters such as module size before exporting the image.
// Prompt: Create a GS1 Data Matrix barcode with AI data "(01)11111111111113" and save as JPEG.
// Tags: gs1,datamatrix,barcode,generation,jpeg,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Data Matrix barcode and saves it as a JPEG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output JPEG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "gs1_datamatrix.jpg");

        // Create a BarcodeGenerator for GS1 Data Matrix with the specified AI data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, "(01)11111111111113"))
        {
            // Optional: set the module (pixel) size of the barcode.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode image as a JPEG file.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"GS1 Data Matrix barcode saved to: {outputPath}");
    }
}