// Title: Generate Mailmark 2D Type 9 Barcode with Customer Content and Save as PNG
// Description: Demonstrates creating a Mailmark 2D Type 9 barcode using Aspose.BarCode, setting required fields including customer content, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as Mailmark 2D. It showcases the use of Mailmark2DCodetext to define postal data, ComplexBarcodeGenerator to render the barcode, and BarCodeImageFormat for image output. Developers often need this pattern for postal automation, tracking, and custom data embedding in mail items.
// Prompt: Create Mailmark2DCodetext Type_9 with CustomerContent, generate PNG via ComplexBarcodeGenerator, and save image. Supply complete valid synthetic Mailmark fields and fitting customer data.
// Tags: mailmark, 2d barcode, type_9, customercontent, png, complexbarcodegenerator, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a Mailmark 2D Type 9 barcode with customer content and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode data, renders the barcode, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Mailmark2DType9.png");

        // Initialize Mailmark 2D code text with required fields.
        var mailmark2D = new Mailmark2DCodetext();
        mailmark2D.UPUCountryID = "JGB ";
        mailmark2D.InformationTypeID = "0";
        mailmark2D.VersionID = "1";
        mailmark2D.Class = "1";
        mailmark2D.SupplyChainID = 384224;
        mailmark2D.ItemID = 16563762;
        mailmark2D.DestinationPostCodeAndDPS = "EF61AH8T ";
        mailmark2D.CustomerContent = "CUST01";
        mailmark2D.DataMatrixType = Mailmark2DType.Type_9;

        // Generate the barcode using ComplexBarcodeGenerator.
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            // Set X-dimension (module size) to 4 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Mailmark 2D Type 9 barcode saved to: {outputPath}");
    }
}