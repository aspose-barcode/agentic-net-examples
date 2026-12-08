// Title: Generate Mailmark 2D Type 7 Barcode and Save as TIFF
// Description: This example creates a Mailmark 2D Type_7 codetext with synthetic data, generates the barcode using Aspose.BarCode's ComplexBarcodeGenerator, and writes the result to a TIFF file.
// Category-Description: Demonstrates Aspose.BarCode complex barcode generation for Mailmark 2D symbology. It showcases the Mailmark2DCodetext class for setting postal fields, the ComplexBarcodeGenerator for rendering, and saving in common image formats. Developers working with postal automation, logistics, or any solution needing Mailmark barcodes can use this pattern to produce compliant images.
// Prompt: Instantiate Mailmark2DCodetext Type_7, generate TIFF image via ComplexBarcodeGenerator, and save file to disk. Supply complete valid synthetic Mailmark fields and fitting customer data.
// Tags: mailmark,2d barcode,generation,tiff,aspose.barcode,complexbarcodegenerator

using System;
using System.IO;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Mailmark 2D Type 7 barcode and saving it as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates Mailmark codetext, generates the barcode, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Mailmark2D_Type7.tif");

        // Initialize and populate the Mailmark 2D codetext with synthetic, valid data
        Mailmark2DCodetext mailmark2D = new Mailmark2DCodetext
        {
            UPUCountryID = "JGB ",
            InformationTypeID = "0",
            VersionID = "1",
            Class = "1",
            SupplyChainID = 123,
            ItemID = 1234,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            DataMatrixType = Mailmark2DType.Type_7,
            CustomerContent = "CUST"
        };

        // Generate the barcode using ComplexBarcodeGenerator and configure rendering options
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            // Set the X-dimension (module size) to 4 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a TIFF image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Mailmark 2D Type 7 barcode saved to: {outputPath}");
    }
}