// Title: Generate Han Xin barcode in ECI mode
// Description: Demonstrates creating a Han Xin barcode with ECI encoding ISO-8859-7 and saving it as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure Han Xin symbology parameters such as EncodeMode and ECIEncoding. It shows the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, which are commonly employed by developers to produce custom barcodes for international text handling and image output.
// Prompt: Generate a Han Xin barcode in ECI mode by setting Parameters.Barcode.HanXin.ECIEncoding to ECIEncodings.ISO_8859_7 and save image.
// Tags: hanxin, eci, barcode, generation, png, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Han Xin barcode in ECI mode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a BarcodeGenerator for Han Xin, configures ECI encoding, and saves the image.
    /// </summary>
    static void Main()
    {
        // Text to encode (Greek characters)
        string codeText = "ΑΒΓΔΕ";

        // Initialize the generator with Han Xin symbology and the text
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, codeText))
        {
            // Set the encode mode to ECI (Extended Channel Interpretation)
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.ECI;

            // Specify the ECI encoding (ISO-8859-7 for Greek)
            generator.Parameters.Barcode.HanXin.ECIEncoding = ECIEncodings.ISO_8859_7;

            // Define output file path
            string outputPath = "HanXin_ECI.png";

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);

            // Inform the user where the file was saved
            Console.WriteLine($"Han Xin barcode saved to {outputPath}");
        }
    }
}