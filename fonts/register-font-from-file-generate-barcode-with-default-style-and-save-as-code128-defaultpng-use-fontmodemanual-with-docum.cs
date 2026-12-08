// Title: Generate Code128 Barcode with Custom Font Registration
// Description: Demonstrates registering a TrueType font from a file, configuring manual font mode, and generating a Code128 barcode saved as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to work with custom fonts using the Aspose.Drawing font backend. It covers registering fonts at runtime, setting FontMode.Manual, and creating barcodes with default styling. Developers creating barcode images for labeling, packaging, or inventory systems often need to embed specific fonts to match branding or regulatory requirements.
// Prompt: Register a font from a file, generate barcode with default style, and save as "code128_default.png". Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: code128, barcode, font, manual, png, aspose.barcode, generation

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
    /// Example program that registers a custom font, generates a Code128 barcode, and saves it as PNG.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point. Registers the font (if present), configures the barcode generator, and saves the image.
        /// </summary>
        static void Main()
        {
            // Path to the custom TrueType font file
            string fontPath = "customfont.ttf";

            // Verify the font file exists before attempting registration
            if (File.Exists(fontPath))
            {
                // Register the font with Aspose.Drawing's font collection
                AsposeFontsLoader.RegisterFontFromFile(fontPath);
                Console.WriteLine($"Registered font from '{fontPath}'.");
            }
            else
            {
                Console.WriteLine($"Font file '{fontPath}' not found. Continuing without custom font.");
            }

            // Create a barcode generator for Code128 with sample text
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Aspose.BarCode"))
            {
                // Enable manual font mode as required by the example
                generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;

                // If the custom font was registered, set its family name for the barcode text
                if (File.Exists(fontPath))
                {
                    // Assume the font family name matches the file name without extension
                    string familyName = Path.GetFileNameWithoutExtension(fontPath);
                    generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = familyName;
                }

                // Save the generated barcode as a PNG image
                generator.Save("code128_default.png", BarCodeImageFormat.Png);
                Console.WriteLine("Barcode saved as 'code128_default.png'.");
            }
        }
    }

    public static class AsposeFontsLoader
    {
        /// <summary>
        /// Adds a font file to Aspose.Drawing's main fonts collection.
        /// </summary>
        /// <param name="fontName">Path to the font file.</param>
        public static void RegisterFontFromFile(string fontName)
        {
            using (Stream fontStream = new FileStream(fontName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                RegisterFontFromStream(fontStream);
            }
        }

        /// <summary>
        /// Adds a font stream to Aspose.Drawing's main fonts collection.
        /// </summary>
        /// <param name="fontStream">Stream containing the font data.</param>
        public static void RegisterFontFromStream(Stream fontStream)
        {
            // Load font into a private collection
            PrivateFontCollection collection = new PrivateFontCollection();
            AddFontData(collection, fontStream);

            // Register the private collection with the installed fonts
            InstalledFontCollection installed = new InstalledFontCollection();
            installed.AddFamilies(collection.Families);
        }

        /// <summary>
        /// Adds font data from a stream to a private fonts collection.
        /// </summary>
        /// <param name="privateCollection">The private fonts collection to populate.</param>
        /// <param name="fontStream">Stream containing the font data.</param>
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