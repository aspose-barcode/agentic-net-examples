// Title: Generate GS1 DataMatrix Barcode and Save as JPEG with UTF‑8 Encoding
// Description: Demonstrates how to create a GS1 DataMatrix barcode using Aspose.BarCode, set UTF‑8 encoding mode, and export the image to JPEG format.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.GS1DataMatrix, DataMatrixEncodeMode.ECI, and ECIEncodings.UTF8. Typical use cases include encoding GS1 application identifiers for product identification and saving the result as a JPEG image. Developers often need to configure encoding, dimensions, and image resolution when generating DataMatrix barcodes for labeling or inventory systems.
// Prompt: Create a GS1 DataMatrix barcode, specify UTF‑8 encoding mode, and export to JPEG with quality 90.
// Tags: gs1, datamatrix, barcode, generation, utf-8, jpeg, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates creating a GS1 DataMatrix barcode with UTF‑8 encoding and saving it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates the barcode and writes the output file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the temporary output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting JPEG file
        string outputPath = Path.Combine(outputDir, "GS1DataMatrix.jpg");

        // Sample GS1 DataMatrix payload containing Application Identifiers
        string codeText = "(01)12345678901231(21)ASPOSE";

        try
        {
            // Initialize the barcode generator for GS1 DataMatrix with the provided text
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, codeText))
            {
                // Configure DataMatrix to use ECI (Extended Channel Interpretation) for UTF‑8 encoding
                generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.ECI;
                generator.Parameters.Barcode.DataMatrix.ECIEncoding = ECIEncodings.UTF8;

                // Optional: set the X dimension (module size) in pixels
                generator.Parameters.Barcode.XDimension.Pixels = 4f;

                // Adjust image resolution; lower DPI can reduce file size (no direct JPEG quality setting)
                generator.Parameters.Resolution = 72f;

                // Save the generated barcode as a JPEG image
                generator.Save(outputPath, BarCodeImageFormat.Jpeg);
            }

            // Inform the user where the barcode image was saved
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}