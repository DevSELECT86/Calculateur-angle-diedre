// Decompiled with JetBrains decompiler
// Type: WindowsFormsApplication1.Properties.Resources
// Assembly: Angle diedre, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C9960029-A76A-4860-9BBE-DE5AAAC5FCE7
// Assembly location: O:\98_Conception-CAO\6-Logiciels maison pour préparateurs\Angle diedre\Angle diedre.exe

using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;


namespace WindowsFormsApplication1.Properties
{
  [DebuggerNonUserCode]
  [GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
  [CompilerGenerated]
  internal class Resources
  {
    private static ResourceManager resourceMan;
    private static CultureInfo resourceCulture;

    internal Resources()
    {
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    internal static ResourceManager ResourceManager
    {
      get
      {
        if (WindowsFormsApplication1.Properties.Resources.resourceMan == null)
          WindowsFormsApplication1.Properties.Resources.resourceMan = new ResourceManager("WindowsFormsApplication1.Properties.Resources", typeof (WindowsFormsApplication1.Properties.Resources).Assembly);
        return WindowsFormsApplication1.Properties.Resources.resourceMan;
      }
    }

    [EditorBrowsable(EditorBrowsableState.Advanced)]
    internal static CultureInfo Culture
    {
      get => WindowsFormsApplication1.Properties.Resources.resourceCulture;
      set => WindowsFormsApplication1.Properties.Resources.resourceCulture = value;
    }

    internal static Bitmap _1
    {
      get => (Bitmap) WindowsFormsApplication1.Properties.Resources.ResourceManager.GetObject("1", WindowsFormsApplication1.Properties.Resources.resourceCulture);
    }

    internal static Bitmap _11
    {
      get => (Bitmap) WindowsFormsApplication1.Properties.Resources.ResourceManager.GetObject("11", WindowsFormsApplication1.Properties.Resources.resourceCulture);
    }
  }
}
