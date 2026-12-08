// Title: Encode uppercase letters in GS1 Composite barcode using Mode 0
// Description: Demonstrates creating a GS1 Composite barcode with uppercase data, setting Mode 0, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure GS1 Composite barcodes. It shows usage of BarcodeGenerator, EncodeTypes, and GS1CompositeBar parameters to control linear and 2D components, a common task when integrating product identification data in retail and logistics applications. Developers often need to customize component types, encoding modes, and output formats for GS1 standards.
// Prompt: Encode uppercase letters using Mode 0 with CodeText "(01)12345678901231|HELLOWORLD" for GS1 Composite barcode and save PNG. Disable GS1CompositeBar.AllowOnlyGS1Encoding for the non-GS1 2D data.
// Tags: gs1-composite, uppercase, mode0, png, barcodegenerator, parameters, aspnet.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Composite barcode containing uppercase letters,
/// configures the 2D component to allow non‑GS1 encoding, and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, applies visual and component settings,
    /// and writes the image to the current directory.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Composite_Uppercase_Mode0.png");

        // Initialize the generator with GS1 Composite type and the required CodeText.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|HELLOWORLD"))
        {
            // Set visual appearance: pixel size of X-dimension and hide the human‑readable text.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2D component type (e.g., CC_B) and the linear component type.
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_B;
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Allow non‑GS1 encoding for the 2D part (required for the uppercase text segment).
            generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}