// Title: Generate Rotated Mailmark 2D Barcode with Aspose.BarCode
// Description: Demonstrates how to create a Mailmark2D complex barcode and rotate the generated image by 90 degrees using the ComplexBarcodeGenerator.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of ComplexBarcodeGenerator together with Mailmark2DCodetext to produce high‑density 2‑D barcodes such as Mailmark. Typical scenarios include shipping labels, logistics tracking, and secure document encoding where rotation of the barcode image is required. Developers often need to adjust rotation, size, and format before embedding the barcode into PDFs or images.
/// Prompt: Enable barcode rotation by setting ComplexBarcodeGenerator RotationAngle property before generating the image.
/// Tags: mailmark2d, barcode rotation, complex barcode, png output, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that creates a Mailmark2D barcode, rotates it, and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Prepares the Mailmark2D codetext, applies rotation, and saves the barcode image.
    /// </summary>
    static void Main()
    {
        // Prepare a Mailmark2D complex codetext with required fields.
        var mailmark = new Mailmark2DCodetext
        {
            VersionID = "1",
            InformationTypeID = "0",
            Class = "1",
            RTSFlag = "0",
            SupplyChainID = 384224,
            ItemID = 16563762,
            DestinationPostCodeAndDPS = "EF61AH8T ",
            DataMatrixType = Mailmark2DType.Type_29,
            CustomerContent = "CUST01"
        };

        // Create the barcode generator using the prepared codetext.
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Set the rotation angle to 90 degrees clockwise.
            generator.Parameters.RotationAngle = 90f;

            // Define the output file path in the current working directory.
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MailmarkRotated.png");

            // Save the rotated barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);

            // Inform the user where the file was saved.
            Console.WriteLine($"Rotated barcode saved to: {outputPath}");
        }
    }
}