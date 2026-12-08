// Title: Generate HIBC LIC Barcodes with Custom Colors
// Description: Demonstrates how to create primary and secondary HIBC LIC barcodes using Aspose.BarCode, applying a blue foreground and light‑gray background for branding.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of HIBCLICPrimaryDataCodetext and HIBCLICSecondaryAndAdditionalDataCodetext classes to encode HIBC LIC data, configure visual appearance, and save the result as PNG images. Developers working with healthcare or logistics labeling often need to generate HIBC LIC barcodes with brand‑specific colors, making this pattern a common requirement.
// Prompt: Generate HIBC LIC barcodes with custom foreground color (blue) and background color (light gray) for branding.
// Tags: hibc, lic, barcode, generation, color, customization, png, aspose.barcode, complexbarcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that creates HIBC LIC primary and secondary barcodes
/// with a blue foreground and light‑gray background, then saves them as PNG files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcodes and writes the output file paths to the console.
    /// </summary>
    static void Main()
    {
        // Create a temporary directory to store the generated barcode images.
        string outputDir = Path.Combine(Path.GetTempPath(), "HIBC_LIC_Example");
        Directory.CreateDirectory(outputDir);

        // ------------------------------------------------------------
        // Primary data HIBC LIC barcode
        // ------------------------------------------------------------
        var primary = new HIBCLICPrimaryDataCodetext
        {
            // Set the barcode type to HIBC QR LIC.
            BarcodeType = EncodeTypes.HIBCQRLIC,
            // Populate the required primary data fields.
            Data = new PrimaryData
            {
                ProductOrCatalogNumber = "12345",
                LabelerIdentificationCode = "A999",
                UnitOfMeasureID = 1
            }
        };

        // Define the file path for the primary barcode image.
        string primaryPath = Path.Combine(outputDir, "HIBCLICPrimary.png");

        // Generate and save the primary barcode with custom colors.
        using (var gen = new ComplexBarcodeGenerator(primary))
        {
            gen.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Blue;      // Foreground (bars) color.
            gen.Parameters.BackColor = Aspose.Drawing.Color.LightGray;        // Background color.
            gen.Parameters.Barcode.XDimension.Pixels = 5f;                    // Set module size.
            gen.Save(primaryPath, BarCodeImageFormat.Png);
        }

        // ------------------------------------------------------------
        // Secondary data HIBC LIC barcode
        // ------------------------------------------------------------
        var secondary = new HIBCLICSecondaryAndAdditionalDataCodetext
        {
            // Set the barcode type to HIBC QR LIC.
            BarcodeType = EncodeTypes.HIBCQRLIC,
            // Define the link character used between primary and secondary data.
            LinkCharacter = '+',
            // Populate secondary and additional data fields.
            Data = new SecondaryAndAdditionalData
            {
                ExpiryDate = DateTime.Now.AddMonths(6),
                ExpiryDateFormat = HIBCLICDateFormat.MMDDYY,
                Quantity = 30,
                LotNumber = "LOT123",
                SerialNumber = "SERIAL123",
                DateOfManufacture = DateTime.Now.AddMonths(-1)
            }
        };

        // Define the file path for the secondary barcode image.
        string secondaryPath = Path.Combine(outputDir, "HIBCLICSecondary.png");

        // Generate and save the secondary barcode with custom colors.
        using (var gen = new ComplexBarcodeGenerator(secondary))
        {
            gen.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Blue;      // Foreground (bars) color.
            gen.Parameters.BackColor = Aspose.Drawing.Color.LightGray;        // Background color.
            gen.Parameters.Barcode.XDimension.Pixels = 5f;                    // Set module size.
            gen.Save(secondaryPath, BarCodeImageFormat.Png);
        }

        // Output the locations of the generated barcode images.
        Console.WriteLine("HIBC LIC barcodes generated:");
        Console.WriteLine(primaryPath);
        Console.WriteLine(secondaryPath);
    }
}