// Title: Generate Mailmark Type 7 Barcode Image
// Description: Demonstrates how to create a Mailmark 2‑D Type 7 barcode with routing and service code fields and save it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of Mailmark2DCodetext and ComplexBarcodeGenerator classes to produce high‑density 2‑D barcodes for postal applications. Developers often need to encode routing information, service codes, and custom data for mail processing, and this snippet illustrates the typical workflow for such scenarios.
// Prompt: Generate a Mailmark type 7 barcode image using specified routing and service code fields.
// Tags: mailmark, type7, barcode generation, png, aspose.barcode, complexbarcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a Mailmark 2‑D Type 7 barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare the output directory where the barcode image will be saved.
        // --------------------------------------------------------------------
        string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "output");
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        // --------------------------------------------------------------
        // Define the full file path for the resulting PNG image file.
        // --------------------------------------------------------------
        string outputPath = Path.Combine(outputFolder, "Mailmark2D_Type7.png");

        // -----------------------------------------------------------------
        // Build the Mailmark 2‑D codetext with required routing and service
        // code fields. The values shown are examples; replace them as needed.
        // -----------------------------------------------------------------
        Mailmark2DCodetext mailmark = new Mailmark2DCodetext
        {
            // Routing fields (example values)
            UPUCountryID = "JGB ",          // 4 characters, trailing space required
            InformationTypeID = "0",
            VersionID = "1",
            Class = "1",
            SupplyChainID = 123456,
            ItemID = 78901234,
            DestinationPostCodeAndDPS = "EF61AH8T ", // exact format, trailing space required

            // Service code field (example customer content, max 6 characters)
            CustomerContent = "SERV01",

            // Select the Mailmark Type 7 specification
            DataMatrixType = Mailmark2DType.Type_7
        };

        // --------------------------------------------------------------
        // Generate the barcode using ComplexBarcodeGenerator and save it.
        // --------------------------------------------------------------
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Set the module size (X‑dimension) to 4 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Mailmark Type 7 barcode saved to: {outputPath}");
    }
}