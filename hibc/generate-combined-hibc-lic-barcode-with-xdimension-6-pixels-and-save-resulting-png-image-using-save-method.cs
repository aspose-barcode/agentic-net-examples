// Title: Generate combined HIBC LIC barcode with custom XDimension and save as PNG
// Description: Demonstrates creating a combined HIBC QR‑LIC barcode, configuring the X‑dimension to 6 pixels, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of Aspose.BarCode.Generation.ComplexBarcodeGenerator together with HIBCLICCombinedCodetext to produce HIBC‑based barcodes. Typical scenarios include healthcare, pharmaceutical, and logistics applications where combined product and lot information must be encoded. Developers often need to set visual parameters such as XDimension and export the barcode to common image formats.
// Prompt: Generate combined HIBC LIC barcode with XDimension 6 pixels and save resulting PNG image using Save method.
// Tags: hibc, lic, combined, barcode, generation, png, xdimension, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a combined HIBC QR‑LIC barcode,
/// sets the X‑dimension to 6 pixels, and saves the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "HIBCLICCombined.png");

        // Initialize the combined HIBC LIC codetext object.
        HIBCLICCombinedCodetext combinedCodetext = new HIBCLICCombinedCodetext
        {
            // Specify the barcode symbology (HIBC QR‑LIC).
            BarcodeType = EncodeTypes.HIBCQRLIC
        };

        // Populate primary data fields (product information).
        combinedCodetext.PrimaryData = new PrimaryData
        {
            ProductOrCatalogNumber = "12345",
            LabelerIdentificationCode = "A999",
            UnitOfMeasureID = 1
        };

        // Populate secondary and additional data fields (lot, expiry, etc.).
        combinedCodetext.SecondaryAndAdditionalData = new SecondaryAndAdditionalData
        {
            ExpiryDate = DateTime.Now,
            ExpiryDateFormat = HIBCLICDateFormat.MMDDYY,
            Quantity = 30,
            LotNumber = "LOT123",
            SerialNumber = "SERIAL123",
            DateOfManufacture = DateTime.Now
        };

        // Create the barcode generator with the combined codetext.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(combinedCodetext))
        {
            // Set the X‑dimension (module width) to 6 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 6f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Combined HIBC LIC barcode saved to: {outputPath}");
    }
}