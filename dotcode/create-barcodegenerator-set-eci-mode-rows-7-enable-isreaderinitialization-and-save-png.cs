// Title: Generate a DotCode barcode with ECI mode, 7 rows, and reader initialization flag
// Description: Demonstrates creating a DotCode barcode, configuring ECI encoding, setting the number of rows, enabling the reader initialization flag, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use the BarcodeGenerator class with DotCode symbology. It covers typical use cases such as setting encoding modes, customizing barcode dimensions, and preparing barcodes for reader initialization, which are common tasks for developers integrating barcode creation into .NET applications.
// Prompt: Create a BarcodeGenerator, set ECI mode, rows 7, enable IsReaderInitialization, and save PNG.
// Tags: dotcode, barcode generation, png, aspose.barcode, aspose.barcode.generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a DotCode barcode with specific settings and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "dotcode.png");

        // Initialize a BarcodeGenerator for DotCode symbology with the sample text "Hello".
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Hello"))
        {
            // Configure the barcode to use ECI (Extended Channel Interpretation) mode with UTF-8 encoding.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

            // Set the number of rows in the DotCode matrix to 7.
            generator.Parameters.Barcode.DotCode.Rows = 7;

            // Enable the reader initialization flag, which helps scanners recognize the barcode format.
            generator.Parameters.Barcode.DotCode.IsReaderInitialization = true;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}