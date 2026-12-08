// Title: Generate MaxiCode barcode with ECI encoding and save as PNG
// Description: Demonstrates configuring MaxiCode to use ECI mode, setting the ISO-8859-7 encoding, assigning text, and exporting the barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode parameters such as encode mode and ECI encoding. It showcases the use of BarcodeGenerator, EncodeTypes, and MaxiCode-specific settings, which are common tasks when creating MaxiCode symbols for logistics and tracking applications. Developers often need to adjust encoding to support international character sets and then render the barcode to standard image formats.
// Prompt: Configure MaxiCodeEncodeMode to ECI, set ECIEncoding to ISO_8859_7, provide text with SetCodeText, generate barcode, and save as PNG.
// Tags: maxicode, eci, png, barcode generation, aspose.barcode

using System;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a MaxiCode barcode using ECI encoding and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Configures the barcode generator, sets ECI parameters,
    /// encodes the provided text, and writes the resulting image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated PNG image.
        string outputPath = "MaxiCode_ECI.png";

        // Initialize a BarcodeGenerator for the MaxiCode symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode))
        {
            // Configure MaxiCode to use ECI (Extended Channel Interpretation) mode.
            generator.Parameters.Barcode.MaxiCode.EncodeMode = MaxiCodeEncodeMode.ECI;

            // Specify the ECI encoding as ISO-8859-7 (Greek character set).
            generator.Parameters.Barcode.MaxiCode.ECIEncoding = ECIEncodings.ISO_8859_7;

            // Set the text to be encoded, providing the same encoding to ensure correct character mapping.
            generator.SetCodeText("Sample Text", Encoding.GetEncoding("ISO-8859-7"));

            // Render and save the barcode image in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }
}