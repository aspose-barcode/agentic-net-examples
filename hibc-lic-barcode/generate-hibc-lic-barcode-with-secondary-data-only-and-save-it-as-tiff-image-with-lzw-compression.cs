// Title: Generate HIBC LIC Barcode with Secondary Data and Save as LZW‑Compressed TIFF
// Description: Demonstrates creating a HIBC LIC barcode that contains only secondary data, then saving the image as a TIFF file using LZW compression.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of the ComplexBarcodeGenerator class together with HIBCLICSecondaryAndAdditionalDataCodetext to produce HIBC‑LIC symbology. Typical use cases include pharmaceutical labeling where secondary information such as expiry date, lot number, and serial number must be encoded. Developers working with HIBC barcodes often need to customize image parameters and output formats, making this snippet a useful reference for generating compliant labels.
// Prompt: Generate a HIBC LIC barcode with secondary data only and save it as a TIFF image with LZW compression.
// Tags: hibc lic barcode, secondary data, tiff, lzw compression, aspose.barcode, complexbarcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a HIBC LIC barcode containing only secondary data
/// and saves it as a LZW‑compressed TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output file.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare the output directory where the generated image will be saved.
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // ---------------------------------------------------------------
        // Build the secondary data payload for the HIBC LIC barcode.
        // ---------------------------------------------------------------
        HIBCLICSecondaryAndAdditionalDataCodetext codetext = new HIBCLICSecondaryAndAdditionalDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCQRLIC,
            Data = new SecondaryAndAdditionalData
            {
                ExpiryDate = DateTime.Now,
                ExpiryDateFormat = HIBCLICDateFormat.MMDDYY,
                Quantity = 30,
                LotNumber = "LOT123",
                SerialNumber = "SERIAL123",
                DateOfManufacture = DateTime.Now
            },
            LinkCharacter = 'S'
        };

        // ---------------------------------------------------------------
        // Generate the barcode image and save it as a TIFF file with LZW compression.
        // ---------------------------------------------------------------
        string outputPath = Path.Combine(outputDir, "HIBCLICSecondary.tiff");
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(codetext))
        {
            // Set the X‑dimension (module width) to 10 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 10;

            // Save the image; the default TIFF options use LZW compression.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        Console.WriteLine($"HIBC LIC barcode with secondary data saved to: {outputPath}");
    }
}