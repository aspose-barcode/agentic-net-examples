// Title: Encode GS1 Composite barcode with AI 90 using Mode 11 and save as PNG
// Description: Demonstrates encoding alphanumeric AI 90 data in a GS1 Composite barcode (Mode 11) and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on GS1 Composite barcode creation. It showcases the use of BarcodeGenerator, EncodeTypes, and related parameter classes to configure linear and 2‑D components, a common requirement for retail and logistics applications that need to embed AI data. Developers often refer to such samples when implementing GS1 standards, composite symbologies, and custom image output formats.
// Prompt: Encode AI 90 alphanumeric data using Mode 11 with CodeText "(01)12345678901231|(90)XYZ123" for GS1 Composite barcode and save PNG.
// Tags: gs1 composite, ai90, mode11, png, barcode generation, aspose.barcode, encode types, code128, cc_a

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Composite barcode containing AI 90 data (Mode 11) and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file name.
        string outputPath = "GS1CompositeMode_11_AI90.png";

        // Initialize the barcode generator with the GS1 Composite symbology and the required CodeText.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|(90)XYZ123"))
        {
            // Set the X‑dimension (module width) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text (CodeText) on the barcode image.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Configure the 2‑D component to use Composite Component (CC) type A.
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Set the linear component to GS1‑Code128, which supports AI encoding.
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the full path of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {Path.GetFullPath(outputPath)}");
    }
}