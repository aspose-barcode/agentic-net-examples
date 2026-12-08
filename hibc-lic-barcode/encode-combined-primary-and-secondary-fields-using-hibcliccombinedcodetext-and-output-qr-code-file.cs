// Title: Encode HIBCLIC Combined Primary and Secondary Data into a QR Code
// Description: Demonstrates how to create a HIBCLIC combined codetext with primary and secondary fields and generate a QR code image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It shows how to use the HIBCLICCombinedCodetext class together with ComplexBarcodeGenerator to produce QR codes that embed both primary product information and secondary/additional data. Developers working with healthcare or logistics barcodes often need to combine multiple data elements into a single HIBC QR code, and this snippet illustrates the typical API usage pattern.
// Prompt: Encode combined primary and secondary fields using HIBCLICCombinedCodetext and output a QR code file.
// Tags: hibclic, combined, primary, secondary, qr, barcode, generation, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a HIBCLIC combined codetext and saves it as a QR code image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates a QR code containing both primary and secondary HIBCLIC data.
    /// </summary>
    static void Main()
    {
        // Determine the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "HIBCLICCombined.png");

        // Create a combined HIBC LIC codetext instance and set the barcode type to QR
        var combinedCodetext = new HIBCLICCombinedCodetext
        {
            BarcodeType = EncodeTypes.HIBCQRLIC
        };

        // Populate primary data fields (product identification)
        combinedCodetext.PrimaryData = new PrimaryData
        {
            ProductOrCatalogNumber = "12345",
            LabelerIdentificationCode = "A999",
            UnitOfMeasureID = 1
        };

        // Populate secondary and additional data fields (expiry, lot, serial, etc.)
        combinedCodetext.SecondaryAndAdditionalData = new SecondaryAndAdditionalData
        {
            ExpiryDate = DateTime.Now,
            ExpiryDateFormat = HIBCLICDateFormat.MMDDYY,
            Quantity = 30,
            LotNumber = "LOT123",
            SerialNumber = "SERIAL123",
            DateOfManufacture = DateTime.Now
        };

        // Generate the QR code using ComplexBarcodeGenerator
        using (var generator = new ComplexBarcodeGenerator(combinedCodetext))
        {
            // Set the X-dimension (module size) for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"HIBCLIC combined QR code saved to: {outputPath}");
    }
}