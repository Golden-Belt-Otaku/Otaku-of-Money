using System;
using System.Reflection;
using System.Windows.Forms;

namespace OtakuOfMoney
{
    public partial class AboutBox : Form
    {
        public AboutBox()
        {
            InitializeComponent();

            Assembly assembly = Assembly.GetExecutingAssembly();
            string product = Attribute<AssemblyProductAttribute>(assembly)?.Product ?? "Otaku of Money";

            Text = "About " + product;
            LogoPictureBox.Image = GameResources.Logo;
            LabelProductName.Text = product;
            LabelVersion.Text = "Version " + assembly.GetName().Version;
            LabelCopyright.Text = Attribute<AssemblyCopyrightAttribute>(assembly)?.Copyright ?? "";
            TextBoxDescription.Text = Attribute<AssemblyDescriptionAttribute>(assembly)?.Description ?? "";
        }

        private static T Attribute<T>(Assembly assembly) where T : Attribute
        {
            return (T)System.Attribute.GetCustomAttribute(assembly, typeof(T));
        }

        private void OKButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
