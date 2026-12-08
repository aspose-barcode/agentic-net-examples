// Title: Generate Mailmark 2D Type 29 barcode and save as PNG
// Description: Demonstrates how to create a synthetic Mailmark 2D barcode using Aspose.BarCode, configure it for Type 29, and export the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, showcasing the use of Mailmark2DCodetext and ComplexBarcodeGenerator classes. Developers often need to produce Mailmark 2D symbols for postal services, requiring specific field values and encoding settings. The snippet illustrates typical setup, parameter tuning, and image saving for integration into mailing workflows.
// Prompt: Instantiate Mailmark2DCodetext, set DataMatrixType to Mailmark2DType.Type_29, generate PNG using ComplexBarcodeGenerator, and save. Supply complete valid synthetic Mailmark fields and fitting customer data.
// Tags: mailmark, datamatrix, barcode generation, png, aspose.barcode, complexbarcodegenerator, mailmark2d

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Mailmark 2D Type 29 barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds a synthetic Mailmark2DCodetext, generates the barcode, and writes the PNG file.
    /// </summary>
    static void Main()
    {
        // ------------------------------------------------------------
        // 1. Prepare synthetic Mailmark 2D data (all required fields)
        // ------------------------------------------------------------
        var mailmark2D = new Mailmark2DCodetext
        {
            UPUCountryID = "JGB ",
            InformationTypeID = "0",
            VersionID = "1",
            Class = "1",
            SupplyChainID = 123,
            ItemID = 1234,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            RTSFlag = "0",
            CustomerContent = "CUST01",
            CustomerContentEncodeMode = DataMatrixEncodeMode.C40,
            DataMatrixType = Mailmark2DType.Type_29
        };

        // ------------------------------------------------------------
        // 2. Generate the barcode and save it as a PNG file
        // ------------------------------------------------------------
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Mailmark2D_Type29.png");
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            // Adjust the X-dimension (module size) for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode image in PNG format
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Mailmark 2D barcode saved to: {outputPath}");
    }
}