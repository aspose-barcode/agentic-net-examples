// Title: Generate Aztec Barcode with Auto SymbolMode and ECI UTF-8 Encoding
// Description: This example creates an Aztec barcode using Auto symbol mode, sets the encode mode to ECI with UTF‑8 character encoding, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for the Aztec symbology. It covers configuring Aztec-specific parameters such as SymbolMode, EncodeMode, and ECIEncoding, then exporting the barcode to a PNG file. Developers working with 2‑D barcodes can use these APIs (BarcodeGenerator, AztecSymbolMode, AztecEncodeMode, ECIEncodings) to customize barcode appearance and encoding for multilingual data.
// Prompt: Generate Aztec barcode Auto SymbolMode with EncodeMode ECI, ECIEncoding UTF8, and export PNG.
// Tags: aztec, barcode, generation, eciencoding, png, aspose.barcode, c#

using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating an Aztec barcode with Auto symbol mode, ECI encoding (UTF‑8), and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and writes it to a file.
    /// </summary>
    static void Main()
    {
        // Define the output file name
        string outputPath = "AztecAutoECI.png";

        // Initialize the barcode generator for Aztec symbology with sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.Aztec, "Sample Text"))
        {
            // Configure Aztec-specific parameters

            // Set symbol mode to Auto so the generator chooses the optimal size
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.Auto;

            // Use ECI (Extended Channel Interpretation) encoding mode
            generator.Parameters.Barcode.Aztec.EncodeMode = AztecEncodeMode.ECI;

            // Specify UTF‑8 as the character set for ECI encoding
            generator.Parameters.Barcode.Aztec.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Aztec barcode saved to {outputPath}");
    }
}