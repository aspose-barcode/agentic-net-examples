// Title: Generate Mailmark 2D Type‑7 Barcode and Save as BMP
// Description: Creates a Mailmark2D codetext with synthetic data, generates a Type‑7 DataMatrix barcode using Aspose.BarCode, and saves the image as a BMP file.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It demonstrates how to use the Mailmark2DCodetext class together with ComplexBarcodeGenerator to produce Mailmark 2‑D barcodes (DataMatrix) for postal applications. Typical use cases include encoding postal routing information, customer identifiers, and supply‑chain data. Developers often need to configure barcode parameters, select a specific DataMatrix type, and export the result to common image formats such as BMP, PNG, or JPEG.
// Prompt: Instantiate Mailmark2DCodetext, set DataMatrixType to Mailmark2DType.Type_7, generate BMP via ComplexBarcodeGenerator, then save image. Supply complete valid synthetic Mailmark fields and fitting customer data.
// Tags: mailmark, datamatrix, barcode generation, bmp, aspose.barcode, complexbarcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates creation of a Mailmark 2‑D Type‑7 barcode and saving it as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds a Mailmark2DCodetext with synthetic values,
    /// generates the barcode using ComplexBarcodeGenerator, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Initialize Mailmark2D codetext with synthetic, but structurally valid, data fields.
        var mailmark2D = new Mailmark2DCodetext
        {
            UPUCountryID = "JGB ",                     // Country identifier (3 characters + space)
            InformationTypeID = "0",                  // Information type identifier
            VersionID = "1",                           // Version of the Mailmark format
            Class = "1",                               // Class of the Mailmark
            SupplyChainID = 384224,                    // Supply‑chain identifier
            ItemID = 16563762,                         // Item identifier
            DestinationPostCodeAndDPS = "EF61AH8T ",   // Destination postcode and DPS
            RTSFlag = "0",                             // Return‑to‑sender flag
            CustomerContent = "CUST01",                // Customer‑specific content
            DataMatrixType = Mailmark2DType.Type_7    // Specify the Type‑7 DataMatrix variant
        };

        // Create a ComplexBarcodeGenerator for the Mailmark2D codetext.
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            // Adjust the X‑dimension (module size) to 4 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Define the output file path in the current working directory.
            string outputPath = Path.Combine(Environment.CurrentDirectory, "Mailmark2D_Type7.bmp");

            // Save the generated barcode as a BMP image.
            generator.Save(outputPath, BarCodeImageFormat.Bmp);

            // Inform the user where the file was saved.
            Console.WriteLine($"Mailmark 2D barcode saved to: {outputPath}");
        }
    }
}