// Title: Generate Mailmark 2D Type 9 Barcode and Save as EMF
// Description: This example creates a Mailmark 2D barcode of Type 9 using Aspose.BarCode, configures required fields, and saves the image as an EMF file.
// Category-Description: Demonstrates the use of Aspose.BarCode's ComplexBarcodeGenerator for creating Mailmark 2D barcodes. The example shows how to populate Mailmark fields, select a specific Mailmark2DType, adjust rendering parameters, and export the result to an EMF vector image. Ideal for developers needing to integrate UK Mailmark 2D barcodes into Windows applications, reporting, or printing workflows.
// Prompt: On Windows, instantiate Mailmark2DCodetext Type_9, generate EMF image using ComplexBarcodeGenerator, and save file to disk. Supply complete valid synthetic Mailmark fields and fitting customer data.
// Tags: mailmark,2d barcode,emf,complexbarcode,aspose.barcode,generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Mailmark 2D Type 9 barcode and saving it as an EMF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a Mailmark2DCodetext, configures the generator,
    /// and writes the barcode image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "Mailmark2DType9.emf");

        // Instantiate and populate the Mailmark2DCodetext with synthetic but valid data.
        var mailmark2D = new Mailmark2DCodetext
        {
            UPUCountryID = "JGB ",
            InformationTypeID = "0",
            VersionID = "1",
            Class = "1",
            SupplyChainID = 123456,
            ItemID = 789012,
            ReturnToSenderPostCode = " QWE2 ",
            CustomerContent = "CUST01",
            DataMatrixType = Mailmark2DType.Type_9
        };

        // Create the ComplexBarcodeGenerator using the configured Mailmark data.
        using (var generator = new ComplexBarcodeGenerator(mailmark2D))
        {
            // Adjust rendering parameters – set X-dimension to 4 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            try
            {
                // Save the generated barcode as an EMF image.
                generator.Save(outputPath, BarCodeImageFormat.Emf);
                Console.WriteLine($"Mailmark 2D Type 9 barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a friendly message if the evaluation license blocks EMF export.
                if (ex.Message.Contains("evaluation"))
                {
                    Console.WriteLine("EMF export requires a valid Aspose.BarCode license.");
                }
                else
                {
                    Console.WriteLine($"Error generating barcode: {ex.Message}");
                }
            }
        }
    }
}