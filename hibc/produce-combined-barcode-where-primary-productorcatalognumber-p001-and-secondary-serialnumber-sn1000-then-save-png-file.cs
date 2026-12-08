// Title: Generate Combined HIBC QRLIC Barcode and Save as PNG
// Description: Demonstrates how to create a combined HIBC QRLIC barcode with a primary product number and a secondary serial number, then save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of HIBCLICCombinedCodetext, ComplexBarcodeGenerator, and related parameter settings to produce combined HIBC barcodes such as QRLIC. Typical scenarios include product labeling, inventory tracking, and regulatory compliance where both catalog and serial information must be encoded in a single barcode. Developers often need to combine primary and secondary data fields and export the barcode to common image formats like PNG.
/// Prompt: Produce combined barcode where primary ProductOrCatalogNumber 'P001' and secondary SerialNumber 'SN1000', then save PNG file.
// Tags: hibc, combined barcode, qrlic, png, aspose.barcode, complexbarcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a combined HIBC QRLIC barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the combined barcode, configures optional parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CombinedHIBC.png");

        // Create a combined HIBC QRLIC codetext container.
        HIBCLICCombinedCodetext combinedCodetext = new HIBCLICCombinedCodetext
        {
            // Set the barcode symbology to HIBC QRLIC.
            BarcodeType = EncodeTypes.HIBCQRLIC
        };

        // Populate primary data (ProductOrCatalogNumber is mandatory).
        combinedCodetext.PrimaryData = new PrimaryData
        {
            ProductOrCatalogNumber = "P001",
            // Placeholder values for required fields.
            LabelerIdentificationCode = "A999",
            UnitOfMeasureID = 1
        };

        // Populate secondary data (SerialNumber).
        combinedCodetext.SecondaryAndAdditionalData = new SecondaryAndAdditionalData
        {
            SerialNumber = "SN1000"
        };

        // Generate the barcode using the complex barcode generator.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(combinedCodetext))
        {
            // Optional: increase the module (pixel) size for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 10;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Combined HIBC LIC barcode saved to: {outputPath}");
    }
}