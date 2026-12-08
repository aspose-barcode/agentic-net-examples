// Title: Generate Data Matrix barcode with C40 encoding and Macro05, saved as JPEG
// Description: This example creates a Data Matrix barcode using C40 encoding mode and Macro05 character set, then saves it as a JPEG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for Data Matrix symbology, focusing on advanced encoding options such as EncodeMode and MacroCharacters. The example uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, which are commonly employed by developers to produce customized barcodes for labeling, inventory, and tracking applications.
// Prompt: Generate a Data Matrix barcode with Parameters.Barcode.DataMatrix.EncodeMode set to C40, MacroCharacters set to Macro05, and save as JPEG.
// Tags: data matrix, c40, macro05, jpeg, barcode generation, aspose.barcode, encode mode, macro characters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Data Matrix barcode with specific encoding settings
/// and saves it as a JPEG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output JPEG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "datamatrix_c40_macro05.jpg");

        // Initialize the barcode generator for Data Matrix symbology with sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleText"))
        {
            // Set the Data Matrix encoding mode to C40.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.C40;

            // Specify the macro character set as Macro05.
            generator.Parameters.Barcode.DataMatrix.MacroCharacters = MacroCharacter.Macro05;

            // Save the generated barcode image as a JPEG file.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
    }
}