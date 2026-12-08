// Title: Generate Data Matrix barcode with extended codetext using Aspose.BarCode
// Description: Demonstrates building a complex Data Matrix codetext with DataMatrixExtCodetextBuilder, setting the extended encode mode, and saving the barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on Data Matrix symbology. It showcases key API classes such as BarcodeGenerator, DataMatrixExtCodetextBuilder, and DataMatrixEncodeMode. Typical use cases include creating barcodes with mixed plain and ECI-encoded data for multilingual applications. Developers often need to construct extended codetext, configure encoding modes, and export the result to common image formats.
// Prompt: Generate a Data Matrix barcode using DataMatrixExtCodetextBuilder to build complex codetext, and save as PNG. Use DataMatrixEncodeMode.Extended with the constructed codetext.
// Tags: data matrix, barcode generation, extended codetext, png, aspose.barcode, datamatrixextcodetextbuilder, encode mode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

namespace DataMatrixExample
{
    /// <summary>
    /// Provides an entry point that creates a Data Matrix barcode with extended codetext
    /// and saves it as a PNG file.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Builds a complex codetext using <see cref="DataMatrixExtCodetextBuilder"/>,
        /// configures the barcode generator for extended encoding, and writes the image to disk.
        /// </summary>
        static void Main()
        {
            // Initialize the builder for constructing extended codetext.
            var builder = new DataMatrixExtCodetextBuilder();

            // Add plain ASCII text.
            builder.AddPlainCodetext("Hello");

            // Add UTF-8 encoded text with ECI (e.g., Japanese characters).
            builder.AddECICodetext(ECIEncodings.UTF8, "犬Right狗");

            // Add UTF-8 encoded text using a specific Data Matrix encode mode (C40).
            builder.AddECICodetextWithEncodeMode(ECIEncodings.UTF8, DataMatrixEncodeMode.C40, "ABCDE");

            // Add plain text using the Text encode mode.
            builder.AddCodetextWithEncodeMode(DataMatrixEncodeMode.Text, "abcde");

            // Retrieve the fully constructed extended codetext string.
            string codetext = builder.GetExtendedCodetext();

            // Create a barcode generator for Data Matrix using the extended codetext.
            using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, codetext))
            {
                // Enable extended encoding mode for the Data Matrix barcode.
                generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Extended;

                // Optionally set the module (pixel) size for better image resolution.
                generator.Parameters.Barcode.XDimension.Pixels = 8f;

                // Save the generated barcode as a PNG image.
                generator.Save("datamatrix_extended.png", BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode has been generated.
            Console.WriteLine("Data Matrix barcode generated: datamatrix_extended.png");
        }
    }
}