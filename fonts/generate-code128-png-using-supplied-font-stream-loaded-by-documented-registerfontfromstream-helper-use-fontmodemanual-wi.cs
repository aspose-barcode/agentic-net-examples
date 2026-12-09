// Title: Generate Code128 PNG with a custom font loaded from a stream
// Description: Demonstrates how to create a Code128 barcode image in PNG format while registering a custom TrueType font from a file stream.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and font handling classes such as FontMode and Aspose.Drawing.Text. Typical scenarios include generating barcodes with brand‑specific typography for packaging, labels, or receipts. Developers often need to load custom fonts at runtime to ensure consistent rendering across environments.
// Prompt: Generate a Code128 PNG using a supplied font stream loaded by the documented RegisterFontFromStream helper. Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: barcode, code128, png, customfont, fontmode.manual, aspose.barcode, aspose.drawing, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Text;

namespace AsposeBarcodeExample
{
    /// <summary>
    /// Provides an entry point that generates a Code128 barcode PNG using a custom font loaded from a stream.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Main method that orchestrates font registration, barcode generation, and image saving.
        /// </summary>
        static void Main()
        {
            // Define output file and barcode text
            string outputPath = "code128.png";
            string codeText = "Sample123";

            // Attempt to register a custom font from a file stream if the file exists
            string fontFilePath = "customfont.ttf";
            if (File.Exists(fontFilePath))
            {
                using (FileStream fontStream = new FileStream(fontFilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    // Register the font so Aspose.BarCode can use it during rendering
                    AsposeFontsLoader.RegisterFontFromStream(fontStream);
                }
            }
            else
            {
                // Inform the user that the custom font was not found; default system fonts will be used
                Console.WriteLine($"Font file '{fontFilePath}' not found. Proceeding with default fonts.");
            }

            // Create a barcode generator for Code128 with the specified text
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Configure barcode dimensions
                generator.Parameters.Barcode.XDimension.Pixels = 4f;
                generator.Parameters.Barcode.BarHeight.Pixels = 80f;

                // Set manual font mode and specify custom font properties for the code text
                generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
                generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "CustomFont";
                generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;
                generator.Parameters.Barcode.CodeTextParameters.Font.Style = FontStyle.Bold;

                // Save the generated barcode as a PNG image
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Notify the user that the barcode image has been saved
            Console.WriteLine($"Barcode saved to '{outputPath}'.");
        }
    }

    // Helper class for loading custom fonts (copied from Aspose documentation)
    public static class AsposeFontsLoader
    {
        public static void RegisterFontFromStream(Stream fontStream)
        {
            // Load font into a private collection
            PrivateFontCollection collection = new PrivateFontCollection();
            AddFontData(collection, fontStream);

            // Register the private collection with the installed fonts
            InstalledFontCollection installed = new InstalledFontCollection();
            installed.AddFamilies(collection.Families);
        }

        public static void AddFontData(PrivateFontCollection privateCollection, Stream fontStream)
        {
            byte[] fontData = new byte[fontStream.Length];
            fontStream.Position = 0;
            fontStream.Read(fontData, 0, fontData.Length);

            IntPtr dataPointer = System.Runtime.InteropServices.Marshal.AllocHGlobal(fontData.Length);
            try
            {
                System.Runtime.InteropServices.Marshal.Copy(fontData, 0, dataPointer, fontData.Length);
                privateCollection.AddMemoryFont(dataPointer, fontData.Length);
            }
            finally
            {
                System.Runtime.InteropServices.Marshal.FreeHGlobal(dataPointer);
            }
        }
    }
}