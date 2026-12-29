using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Shared.Common.Interfaces
{
    public interface ICryptUtil
    {
        string EncryptString(string Message);

        string EncryptToDecrypt(string plainText);

        string Decrypt(string encryptedText);
    }
}
