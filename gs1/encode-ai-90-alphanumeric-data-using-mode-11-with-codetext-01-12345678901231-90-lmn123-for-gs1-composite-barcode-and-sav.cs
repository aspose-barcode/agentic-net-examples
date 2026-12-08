// Title: Generate GS1 Composite barcode with AI 90 alphanumeric data (Mode 11) and save as PNG
// Description: Demonstrates encoding AI 90 alphanumeric data using Mode 11 in a GS1 Composite barcode and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on GS1 Composite barcode creation. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to configure barcode parameters such as X‑dimension, component types, and human‑readable text. Developers often need to generate GS1 Composite symbols for retail and logistics, embedding Application Identifiers like AI‑90 with alphanumeric data.
// Prompt: Encode AI 90 alphanumeric data using Mode 11 with CodeText "(01)12345678901231|(90)LMN123" for GS1 Composite barcode and save PNG.
// Tags: gs1 composite, ai 90, mode 11, barcode generation, png, aspose.barcode, encode types, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a GS1 Composite barcode containing AI‑90 alphanumeric data (Mode 11) and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1CompositeMode_11.png");

        try
        {
            // Initialize the generator with GS1 Composite type and the required CodeText.
            using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, "(01)12345678901231|(90)LMN123"))
            {
                // Set the X-dimension (module width) to 2 pixels for better readability.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

                // Hide the human‑readable text because the composite barcode already encodes the data.
                generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

                // Configure the 2D component of the composite barcode to use CC‑A (Composite Component A).
                generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

                // Set the linear component to GS1‑Code128, which is required for GS1 Composite symbols.
                generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

                // Save the generated barcode as a PNG image to the specified path.
                generator.Save(outputPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}