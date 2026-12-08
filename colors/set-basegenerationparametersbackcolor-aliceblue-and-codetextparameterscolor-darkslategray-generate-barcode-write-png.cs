// Title: Generate Code128 barcode with custom colors and save as PNG
// Description: Demonstrates how to set the background and code text colors using Aspose.BarCode, generate a Code128 barcode, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BaseGenerationParameters and CodeTextParameters to customize barcode appearance. Developers commonly need to adjust colors, sizes, and formats when creating barcodes for branding or UI integration. The example shows typical API classes such as BarcodeGenerator, EncodeTypes, and BarCodeImageFormat, useful for quick image output in .NET applications.
// Prompt: Set BaseGenerationParameters.BackColor AliceBlue and CodeTextParameters.Color DarkSlateGray, generate barcode, write PNG.
// Tags: code128, barcode generation, png, aspose.barcodes, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode with custom background and text colors and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a BarcodeGenerator, configures colors, saves the image, and outputs the file path.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file name
        string outputFile = "barcode.png";

        // Initialize the generator with Code128 symbology and sample data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the background color to AliceBlue
            generator.Parameters.BackColor = Aspose.Drawing.Color.AliceBlue;

            // Set the code text (human‑readable) color to DarkSlateGray
            generator.Parameters.Barcode.CodeTextParameters.Color = Aspose.Drawing.Color.DarkSlateGray;

            // Save the generated barcode as a PNG image
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Output the full path of the saved image
        Console.WriteLine($"Barcode image saved to: {Path.GetFullPath(outputFile)}");
    }
}