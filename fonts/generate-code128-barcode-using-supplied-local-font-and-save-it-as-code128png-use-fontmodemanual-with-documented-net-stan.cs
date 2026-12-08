// Title: Generate Code128 barcode with custom TrueType font
// Description: Demonstrates how to load a local TrueType font and use it to render a Code128 barcode, saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating font handling and barcode rendering. It showcases the use of BarcodeGenerator, EncodeTypes, FontMode, and Aspose.Drawing font classes to apply custom fonts. Developers often need to embed brand-specific fonts in barcodes for branding or compliance, and this pattern provides a reusable approach.
// Prompt: Generate a Code128 barcode using a supplied local font and save it as "code128.png". Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: code128, barcode, custom font, manual fontmode, png, aspose.barcode, generation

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
    /// Demonstrates generating a Code128 barcode using a custom TrueType font and saving it as a PNG file.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point of the example. Loads the custom font, configures the barcode generator, and saves the image.
        /// </summary>
        static void Main()
        {
            // Build the full path to the custom font file located alongside the executable.
            string fontPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "customfont.ttf");

            // Verify that the font file exists before attempting to register it.
            if (!File.Exists(fontPath))
            {
                Console.WriteLine($"Font file not found: {fontPath}");
                return;
            }

            // Register the custom font with the Aspose.Drawing font collections.
            AsposeFontsLoader.RegisterFontFromFile(fontPath);

            // Create a barcode generator for Code128 with the desired text.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "SampleText"))
            {
                // Set basic barcode dimensions.
                generator.Parameters.Barcode.XDimension.Pixels = 4f;
                generator.Parameters.Barcode.BarHeight.Pixels = 80f;

                // Configure manual font mode to use the custom font.
                generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
                generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "CustomFont";
                generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;
                generator.Parameters.Barcode.CodeTextParameters.Font.Style = FontStyle.Bold;

                // Save the generated barcode as a PNG image.
                generator.Save("code128.png", BarCodeImageFormat.Png);
            }

            Console.WriteLine("Barcode saved as code128.png");
        }
    }

    /// <summary>
    /// Helper class for loading TrueType fonts into the Aspose.Drawing font collections.
    /// </summary>
    public static class AsposeFontsLoader
    {
        /// <summary>
        /// Registers a font from a file path.
        /// </summary>
        /// <param name="fontName">Full path to the TrueType font file.</param>
        public static void RegisterFontFromFile(string fontName)
        {
            // Open the font file as a read‑only stream.
            using (Stream fontStream = new FileStream(fontName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                RegisterFontFromStream(fontStream);
            }
        }

        /// <summary>
        /// Registers a font from an open stream.
        /// </summary>
        /// <param name="fontStream">Stream containing the font data.</param>
        public static void RegisterFontFromStream(Stream fontStream)
        {
            // Create a private collection to hold the font temporarily.
            PrivateFontCollection collection = new PrivateFontCollection();
            AddFontData(collection, fontStream);

            // Add the loaded font families to the installed collection so Aspose.Drawing can use them.
            InstalledFontCollection installed = new InstalledFontCollection();
            installed.AddFamilies(collection.Families);
        }

        /// <summary>
        /// Reads font data from a stream and adds it to a private font collection.
        /// </summary>
        /// <param name="privateCollection">The private font collection to populate.</param>
        /// <param name="fontStream">Stream containing the raw font bytes.</param>
        public static void AddFontData(PrivateFontCollection privateCollection, Stream fontStream)
        {
            // Allocate a byte array sized to the stream length.
            byte[] fontData = new byte[fontStream.Length];
            fontStream.Position = 0;
            fontStream.Read(fontData, 0, fontData.Length);

            // Allocate unmanaged memory and copy the font data into it.
            IntPtr dataPointer = Marshal.AllocHGlobal(fontData.Length);
            try
            {
                Marshal.Copy(fontData, 0, dataPointer, fontData.Length);
                // Register the font from memory.
                privateCollection.AddMemoryFont(dataPointer, fontData.Length);
            }
            finally
            {
                // Ensure the unmanaged memory is released even if an exception occurs.
                Marshal.FreeHGlobal(dataPointer);
            }
        }
    }
}