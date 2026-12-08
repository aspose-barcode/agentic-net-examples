// Title: Generate HIB CLIC Primary Data QR Code as PNG
// Description: Demonstrates creating a complex HIB CLIC primary data barcode using Aspose.BarCode, configuring X‑dimension, and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It shows how to use ComplexBarcodeGenerator with HIBCLICPrimaryDataCodetext, set barcode parameters such as XDimension, and output an image. Developers working with healthcare or logistics labeling often need to create HIBC QR codes that embed product and labeler information, and this snippet illustrates the typical API workflow.
// Prompt: Configure ComplexBarcodeGenerator with HIBCLICPrimaryDataCodetext, set Parameters.Barcode.XDimension.Pixels to 4, and generate PNG file.
// Tags: hibc, complex barcode, qr code, png, aspnet, aspose.barcode, generation, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generation of a HIBC QRLIC primary data barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that builds the barcode, configures dimensions, and writes the image file.
    /// </summary>
    static void Main(string[] args)
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HIBCLICPrimary.png");

        // Create a HIB CLIC primary data codetext object and configure its properties.
        var complexCodetext = new HIBCLICPrimaryDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCQRLIC,
            Data = new PrimaryData
            {
                ProductOrCatalogNumber = "12345",
                LabelerIdentificationCode = "A999",
                UnitOfMeasureID = 1
            }
        };

        // Initialize the complex barcode generator with the prepared codetext.
        using (var generator = new ComplexBarcodeGenerator(complexCodetext))
        {
            // Set the X-dimension (module width) to 4 pixels for higher resolution.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode image to the specified path (PNG format by default).
            generator.Save(outputPath);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}