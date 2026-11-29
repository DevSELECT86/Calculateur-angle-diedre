// Decompiled with JetBrains decompiler
// Type: WindowsFormsApplication1.Program
// Assembly: Angle diedre, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C9960029-A76A-4860-9BBE-DE5AAAC5FCE7
// Assembly location: O:\98_Conception-CAO\6-Logiciels maison pour préparateurs\Angle dièdre\Angle diedre.exe

using System;
using System.Windows.Forms;


namespace WindowsFormsApplication1
{
  internal static class Program
  {
    [STAThread]
    private static void Main()
    {
      Application.EnableVisualStyles();
      Application.SetCompatibleTextRenderingDefault(false);
      Application.Run((Form) new Form1());
    }
  }
}
