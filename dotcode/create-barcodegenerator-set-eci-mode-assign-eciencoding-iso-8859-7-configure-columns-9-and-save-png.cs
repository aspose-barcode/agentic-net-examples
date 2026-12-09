// Title: Generate DotCode barcode with ECI encoding and custom columns
// Description: Demonstrates creating a DotCode barcode, enabling ECI mode, setting ISO-8859-7 encoding, configuring 9 columns, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class together with EncodeTypes, DotCodeEncodeMode, and ECIEncodings to produce barcodes that contain non‑Latin characters. Typical use cases include internationalized data representation, custom layout control (e.g., column count), and exporting to common image formats. Developers often need to configure ECI settings and barcode parameters to meet specific encoding standards and visual requirements.
// Prompt: Create a BarcodeGenerator, set ECI mode, assign ECIEncoding ISO_8859_7, configure columns 9, and save PNG.
// Tags: dotcode, eci, encoding, columns, png, aspose.barcode, barcode generation, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DotCode barcode with ECI encoding and a custom column count,
/// then saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file name.
        string outputPath = "dotcode.png";

        // Initialize the barcode generator for DotCode symbology with Greek characters.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "ΑΒΓΔΕ"))
        {
            // Enable ECI (Extended Channel Interpretation) mode.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;

            // Set the specific ECI encoding to ISO‑8859‑7 (Greek).
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.ISO_8859_7;

            // Configure the barcode to use 9 columns.
            generator.Parameters.Barcode.DotCode.Columns = 9;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the full path of the saved barcode image.
        Console.WriteLine($"Barcode saved to {Path.GetFullPath(outputPath)}");
    }
}