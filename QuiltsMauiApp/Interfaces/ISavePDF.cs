using System;
using System.Collections.Generic;
using System.Text;

namespace QuiltsMobileApp.Interfaces
{
    public interface ISavePDF
    {
        void SavePDFFromByte(byte[] pdfByte, string filename);
    }
}
