// Title: Create Data Matrix barcode with Macro05 and save as JPEG
// Description: Demonstrates how to generate a Data Matrix barcode, set the macro character to Macro05 (placed first), and save the image as a JPEG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and macro character settings for Data Matrix symbology. Typical scenarios include encoding structured data for packaging, inventory tracking, and document automation where macro characters are required. Developers often need to configure macro characters, control placement, and export barcodes to common image formats.
// Prompt: Create a Data Matrix barcode with Parameters.Barcode.DataMatrix.MacroCharacters set to Macro05, ensure macro appears first, and save as JPEG.
// Tags: data matrix, macro character, jpeg, barcode generation, aspose.barcode, encodetypes, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a Data Matrix barcode with Macro05 and saves it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures macro settings, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output JPEG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixMacro05.jpg");

        // Initialize the barcode generator for Data Matrix symbology with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleData"))
        {
            // Set the macro character to Macro05; Aspose.BarCode automatically places it as the first character.
            generator.Parameters.Barcode.DataMatrix.MacroCharacters = MacroCharacter.Macro05;

            // Save the generated barcode image as a JPEG file.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Data Matrix barcode with Macro05 saved to: {outputPath}");
    }
}