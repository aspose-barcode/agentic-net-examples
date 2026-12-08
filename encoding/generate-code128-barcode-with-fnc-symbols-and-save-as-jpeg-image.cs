// Title: Generate Code128 Barcode with FNC Symbols and Save as JPEG
// Description: Demonstrates creating a Code128 barcode that includes FNC1, FNC2, and FNC3 symbols, then saving the result as a JPEG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.Code128. It illustrates adding function characters (FNC) to the barcode data, configuring basic visual parameters, and exporting the barcode to a common image format. Developers working with product labeling, inventory systems, or custom scanning solutions often need to embed FNC symbols and generate image files for downstream processing.
// Prompt: Generate a Code128 barcode with FNC symbols and save as JPEG image.
// Tags: code128, fnc, barcode, generation, jpeg, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a Code128 barcode containing FNC symbols and saves it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the barcode text with FNC characters, creates the barcode, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Prepare code text with FNC symbols (FNC1, FNC2, FNC3)
        string fnc1 = ((char)200).ToString(); // FNC1
        string fnc2 = ((char)201).ToString(); // FNC2
        string fnc3 = ((char)202).ToString(); // FNC3
        string codeText = "Aspose" + fnc1 + fnc2 + fnc3;

        // Determine output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code128FNC.jpg");

        // Generate the barcode using Code128 symbology and save it as a JPEG image
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}