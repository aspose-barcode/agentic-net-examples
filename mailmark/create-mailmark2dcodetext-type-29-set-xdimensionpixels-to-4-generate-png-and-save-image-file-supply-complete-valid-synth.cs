// Title: Generate Mailmark 2D Type 29 Barcode and Save as PNG
// Description: Demonstrates creating a Mailmark 2D barcode (type 29) with synthetic data, configuring the X-dimension to 4 pixels, and exporting the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, illustrating how to use the ComplexBarcodeGenerator and Mailmark2DCodetext classes to produce postal Mailmark 2D symbols. Typical use cases include automating mail sorting, tracking, and verification in logistics and mailing applications. Developers often need to set specific barcode parameters such as X-dimension, format, and custom data fields to meet postal standards.
// Prompt: Create Mailmark2DCodetext Type_29, set XDimension.Pixels to 4, generate PNG, and save image file. Supply complete valid synthetic Mailmark fields and fitting customer data.
// Tags: mailmark, 2d barcode, type_29, xdimension, png, aspose.barcode, complexbarcodegenerator, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates a Mailmark 2D Type 29 barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that builds the Mailmark 2D codetext, configures barcode parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Mailmark2D_Type29.png");

        // Create Mailmark 2D codetext with synthetic data fields required by the standard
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
            CustomerContent = "CUST01",
            DataMatrixType = Mailmark2DType.Type_29
        };

        // Initialize the complex barcode generator with the Mailmark codetext
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            // Set the X-dimension (module size) to 4 pixels for higher resolution
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Mailmark 2D Type 29 barcode saved to: {outputPath}");
    }
}