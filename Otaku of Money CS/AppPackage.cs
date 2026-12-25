using System;
using System.Runtime.InteropServices;
using System.Text;

namespace OtakuOfMoney
{
    /// <summary>
    /// Tells whether the program runs from its MSIX package (see the "Otaku of Money Package" project)
    /// or from an ordinary folder.
    /// </summary>
    internal static class AppPackage
    {
        private const int ErrorInsufficientBuffer = 122;

        private static readonly Lazy<bool> Packaged = new Lazy<bool>(Detect);

        /// <summary>True when Windows started the program from an installed MSIX package.</summary>
        public static bool IsPackaged
        {
            get { return Packaged.Value; }
        }

        private static bool Detect()
        {
            try
            {
                // Without a package the call answers APPMODEL_ERROR_NO_PACKAGE. With one it asks
                // for a buffer to put the package name in, which is all there is to know here.
                int length = 0;
                return GetCurrentPackageFullName(ref length, null) == ErrorInsufficientBuffer;
            }
            catch (EntryPointNotFoundException)
            {
                // Windows 7 has no packages.
                return false;
            }
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetCurrentPackageFullName(ref int packageFullNameLength, StringBuilder packageFullName);
    }
}
