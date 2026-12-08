// Title: Generate GS1 Code128 barcode with UTF-8 encoding and save as JPEG
// Description: Demonstrates creating a GS1 Code128 barcode using Aspose.BarCode, encoding the data in UTF-8, and saving the image as a JPEG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.GS1Code128. Typical use cases include generating GS1-compliant barcodes for product identification and retail labeling. Developers often need to set code text, encoding, and image parameters before saving the barcode in various formats.
// Prompt: Generate a GS1 Code128 barcode using UTF-8 encoding and save as JPEG.
// Tags: gs1code128, barcode generation, utf-8, jpeg, aspose.barcode, encoding, image saving

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a GS1 Code128 barcode with UTF-8 encoding and saving it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures the barcode generator,
    /// generates the barcode, and saves it to a JPEG file.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory for the generated barcode image
        string outputDir = Path.Combine(Path.GetTempPath(), "Gs1Code128Example");
        // Ensure the directory exists
        Directory.CreateDirectory(outputDir);
        // Define the full path for the output JPEG file
        string outputPath = Path.Combine(outputDir, "gs1code128.jpg");

        try
        {
            // Initialize the barcode generator for GS1 Code128 with empty initial text
            using (var generator = new BarcodeGenerator(EncodeTypes.GS1Code128, string.Empty))
            {
                // GS1 Code128 requires GS1 formatted text, e.g., (01)GTIN-14
                string gs1Text = "(01)01234567890128";
                // Set the code text using UTF-8 encoding
                generator.SetCodeText(gs1Text, Encoding.UTF8);
                // Adjust the X-dimension (module width) of the barcode in pixels
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                // Save the generated barcode as a JPEG image
                generator.Save(outputPath, BarCodeImageFormat.Jpeg);
            }

            // Inform the user where the barcode image was saved
            Console.WriteLine($"GS1 Code128 barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}