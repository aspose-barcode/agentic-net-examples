// Title: Generate Mailmark 2D Type 7 Barcode and Save as PNG
// Description: Demonstrates creating a Mailmark 2D codetext with synthetic data, setting the X‑dimension, generating a PNG image, and saving it to a temporary folder.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, illustrating how to use the ComplexBarcodeGenerator with Mailmark2DCodetext to produce postal Mailmark 2D symbols. It showcases key API classes such as Mailmark2DCodetext, ComplexBarcodeGenerator, and BarCodeImageFormat, which are commonly used for creating, customizing, and exporting Mailmark barcodes in logistics and mailing applications. Developers often need to configure parameters like XDimension and select output formats for integration into automated mailing workflows.
// Prompt: Create Mailmark2DCodetext with Type_7, set generator.Parameters.Barcode.XDimension.Pixels to 4, generate PNG, and save. Supply complete valid synthetic Mailmark fields and fitting customer data.
// Tags: mailmark, 2d barcode, type_7, xdimension, png, aspose.barcode, complexbarcodegenerator, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a Mailmark 2D Type 7 barcode using Aspose.BarCode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates synthetic Mailmark data, configures the barcode generator, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Prepare output directory in the system temporary folder
        string outputDir = Path.Combine(Path.GetTempPath(), "MailmarkDemo");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "Mailmark2D_Type7.png");

        // Create Mailmark 2D codetext with synthetic data fields
        Mailmark2DCodetext mailmark2D = new Mailmark2DCodetext
        {
            UPUCountryID = "JGB ",
            InformationTypeID = "0",
            VersionID = "1",
            Class = "1",
            SupplyChainID = 384224,
            ItemID = 16563762,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            RTSFlag = "0",
            ReturnToSenderPostCode = " QWE2 ",
            CustomerContent = "CUSTOM",
            DataMatrixType = Mailmark2DType.Type_7
        };

        // Initialize the complex barcode generator with the Mailmark codetext
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            // Set the X‑dimension of the barcode modules to 4 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Mailmark 2D Type 7 barcode saved to: {outputPath}");
    }
}