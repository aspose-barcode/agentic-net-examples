// Title: Generate Codablock‑F barcode with specific rows and columns
// Description: Demonstrates creating a Codablock‑F barcode with a short numeric payload, configuring rows to 44 and columns to auto‑size, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.CodablockF. It shows setting Codablock‑F specific parameters such as rows, columns, and X‑dimension, which are common tasks when customizing 2‑D barcodes for packaging, inventory, or document automation. Developers often need to adjust these settings to meet size constraints or scanning requirements, and this snippet serves as a reference for those scenarios.
// Prompt: Generate a Codablock‑F barcode with a fitting short numeric payload, Rows 44, Columns 0, and save PNG.
// Tags: codablock-f, barcode generation, png output, aspose.barcode, encode types, x-dimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codablock‑F barcode with custom rows and columns and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures parameters, and writes the image file.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir); // Ensure the directory exists

        // Build the full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "CodablockFRows44.png");

        // Initialize the barcode generator with Codablock‑F symbology and a short numeric payload
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, "1234567890"))
        {
            // Set the number of rows to 44; columns set to 0 lets the library choose the optimal value
            generator.Parameters.Barcode.Codablock.Rows = 44;
            generator.Parameters.Barcode.Codablock.Columns = 0;

            // Define the X‑dimension (module width) in pixels for better visual clarity
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}