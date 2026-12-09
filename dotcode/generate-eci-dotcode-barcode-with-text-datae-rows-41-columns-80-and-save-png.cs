// Title: Generate ECI DotCode barcode and save as PNG
// Description: Demonstrates creating a DotCode barcode with ECI encoding, specifying rows and columns, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure DotCode parameters such as size, encode mode, and ECI character set using the BarcodeGenerator class. Typical use cases include generating high‑density 2‑D barcodes for data encoding in logistics, inventory, or document management systems. Developers often need to customize barcode dimensions and encoding to meet specific scanning requirements.
// Prompt: Generate an ECI DotCode barcode with text 'DataE', rows 41, columns 80, and save PNG.
// Tags: dotcode, eci, barcode generation, png, aspnet, aspnetcore, aspose.barcode, 2d barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ECI DotCode barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a BarcodeGenerator, configures DotCode parameters,
    /// saves the barcode image, and handles any exceptions.
    /// </summary>
    static void Main()
    {
        // Output file name for the generated barcode image
        const string outputFile = "DotCode_ECI.png";

        try
        {
            // Initialize the generator with DotCode symbology and the data to encode
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "DataE"))
            {
                // Set the number of rows and columns for the DotCode matrix
                generator.Parameters.Barcode.DotCode.Rows = 41;
                generator.Parameters.Barcode.DotCode.Columns = 80;

                // Configure the encode mode to use ECI (Extended Channel Interpretation)
                generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;

                // Specify the ECI encoding (UTF-8) for the barcode data
                generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

                // Save the generated barcode as a PNG image
                generator.Save(outputFile, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode saved to {outputFile}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}