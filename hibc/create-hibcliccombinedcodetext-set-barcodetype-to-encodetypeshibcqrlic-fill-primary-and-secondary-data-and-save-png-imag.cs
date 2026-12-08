// Title: Generate HIBC QRLIC Combined Barcode and Save as PNG
// Description: Demonstrates creating a HIBCLICCombinedCodetext, configuring primary and secondary data, generating a HIBC QRLIC barcode, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of ComplexBarcodeGenerator, HIBCLICCombinedCodetext, and EncodeTypes to produce HIBC QRLIC barcodes, which are commonly required in healthcare, logistics, and inventory management systems for encoding product, lot, and expiration information. Developers looking for guidance on creating combined HIBC barcodes with primary and secondary data will find this pattern useful.
// Prompt: Create HIBCLICCombinedCodetext, set BarcodeType to EncodeTypes.HIBCQRLIC, fill primary and secondary data, and save PNG image.
// Tags: hibc,qrlic,combinedcodetext,barcode generation,aspose.barcode,png,complexbarcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a HIBC QRLIC combined barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the combined codetext, configures barcode parameters, and writes the image to disk.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Prepare output directory and file path
        string outputDir = Path.Combine(Path.GetTempPath(), "HIBCLICExample");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "HIBCLICCombined.png");

        // Create combined HIBC LIC codetext and set the barcode type to HIBC QRLIC
        HIBCLICCombinedCodetext combinedCodetext = new HIBCLICCombinedCodetext
        {
            BarcodeType = EncodeTypes.HIBCQRLIC
        };

        // Populate primary data (product information)
        combinedCodetext.PrimaryData = new PrimaryData
        {
            ProductOrCatalogNumber = "12345",
            LabelerIdentificationCode = "A999",
            UnitOfMeasureID = 1
        };

        // Populate secondary and additional data (expiry, lot, serial, etc.)
        combinedCodetext.SecondaryAndAdditionalData = new SecondaryAndAdditionalData
        {
            ExpiryDate = DateTime.Now,
            ExpiryDateFormat = HIBCLICDateFormat.MMDDYY,
            Quantity = 30,
            LotNumber = "LOT123",
            SerialNumber = "SERIAL123",
            DateOfManufacture = DateTime.Now
        };

        // Generate the barcode using ComplexBarcodeGenerator
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(combinedCodetext))
        {
            // Set X‑dimension (module size) to 10 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 10;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"HIBC LIC combined barcode saved to: {outputPath}");
    }
}