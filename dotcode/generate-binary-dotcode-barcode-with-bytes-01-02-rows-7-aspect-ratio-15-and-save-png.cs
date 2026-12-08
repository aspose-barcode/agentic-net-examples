// Title: Generate Binary DotCode Barcode and Save as PNG
// Description: This example creates a Binary DotCode barcode from the byte sequence 01 02, configures rows and aspect ratio, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with EncodeTypes.DotCode. It shows how to set binary data, adjust DotCode-specific parameters such as rows and aspect ratio, and export the result to a PNG image. Ideal for developers needing to embed DotCode barcodes in applications for product tracking, inventory, or data encoding scenarios.
// Prompt: Generate a Binary DotCode barcode with bytes 01 02, rows 7, aspect ratio 1.5, and save PNG.
// Tags: dotcode, binary, barcode, generation, png, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Binary DotCode barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its properties, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated PNG image.
        const string outputPath = "dotcode_binary.png";

        // Initialize the BarcodeGenerator with the DotCode symbology.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode))
        {
            // Set the barcode's data to the binary byte array { 0x01, 0x02 }.
            generator.SetCodeText(new byte[] { 0x01, 0x02 });

            // Configure DotCode-specific parameters.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary; // Use binary encoding mode.
            generator.Parameters.Barcode.DotCode.Rows = 7;                               // Set the number of rows.
            generator.Parameters.Barcode.DotCode.AspectRatio = 1.5f;                     // Set the aspect ratio.

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output a confirmation message with the location of the saved file.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}