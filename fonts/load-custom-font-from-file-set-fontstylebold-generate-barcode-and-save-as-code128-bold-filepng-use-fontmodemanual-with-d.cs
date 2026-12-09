// Title: Generate Code128 barcode with bold custom font
// Description: Demonstrates loading a TrueType font from a file, applying a bold style, and generating a Code128 barcode saved as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on custom font handling using FontMode.Manual. It showcases the use of BarcodeGenerator, FontMode, and Aspose.Drawing font collections to render barcodes with specific typography, a common requirement for branding and compliance in labeling applications.
// Prompt: Load a custom font from a file, set FontStyle.Bold, generate barcode, and save as "code128_bold_file.png". Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: code128, barcode, generation, png, custom font, manual, aspose.barcode, fontmode

using System;
using System.IO;
using System.Runtime.InteropServices;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Text;

namespace BarcodeExample
{
    /// <summary>
    /// Example program that generates a Code128 barcode using a custom bold font.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point. Loads a custom TrueType font, configures the barcode generator, and saves the image.
        /// </summary>
        static void Main()
        {
            // Path to the custom TrueType font file.
            string fontPath = "customfont.ttf";

            // Verify that the font file exists before proceeding.
            if (!File.Exists(fontPath))
            {
                Console.WriteLine($"Font file not found: {fontPath}");
                return;
            }

            // Register the custom font with the Aspose.Drawing font collections.
            RegisterFontFromFile(fontPath);

            // Create a barcode generator for Code128 with the desired text.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
            {
                // Use manual font mode so we can apply the custom font.
                generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;

                // Apply bold style to the font.
                generator.Parameters.Barcode.CodeTextParameters.Font.Style = FontStyle.Bold;

                // Save the generated barcode as a PNG image.
                generator.Save("code128_bold_file.png", BarCodeImageFormat.Png);
            }

            Console.WriteLine("Barcode saved as code128_bold_file.png");
        }

        // Registers a font from a file by opening a stream and delegating to RegisterFontFromStream.
        public static void RegisterFontFromFile(string fontFile)
        {
            using (Stream fontStream = new FileStream(fontFile, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                RegisterFontFromStream(fontStream);
            }
        }

        // Registers a font from a stream by adding it to a private collection and then to the installed collection.
        public static void RegisterFontFromStream(Stream fontStream)
        {
            PrivateFontCollection collection = new PrivateFontCollection();
            AddFontData(collection, fontStream);

            InstalledFontCollection installed = new InstalledFontCollection();
            installed.AddFamilies(collection.Families);
        }

        // Reads font data from the stream and adds it to the private font collection using unmanaged memory.
        public static void AddFontData(PrivateFontCollection privateCollection, Stream fontStream)
        {
            byte[] fontData = new byte[fontStream.Length];
            fontStream.Position = 0;
            fontStream.Read(fontData, 0, fontData.Length);

            IntPtr dataPointer = Marshal.AllocHGlobal(fontData.Length);
            try
            {
                Marshal.Copy(fontData, 0, dataPointer, fontData.Length);
                privateCollection.AddMemoryFont(dataPointer, fontData.Length);
            }
            finally
            {
                Marshal.FreeHGlobal(dataPointer);
            }
        }
    }
}