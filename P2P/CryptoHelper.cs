using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

/// <summary>
/// CryptoHelper դասը պատասխանատու է տեքստի
/// սիմետրիկ գաղտնագրման (Encrypt) և ապագաղտնագրման (Decrypt) համար
/// AES ալգորիթմի միջոցով
/// </summary>
public static class CryptoHelper
{
    /// <summary>
    /// Գաղտնի բանալի (Key)
    /// 32 բայթ = 256-bit, անհրաժեշտ է AES-256-ի համար
    /// DEMO-ի համար hardcoded է,
    /// production-ում պարտադիր պետք է անվտանգ ձևով գեներացվի ու փոխանակվի
    /// </summary>
    private static readonly byte[] Key =
        Encoding.UTF8.GetBytes("1234567890ABCDEF1234567890ABCDEF");

    /// <summary>
    /// Initialization Vector (IV)
    /// 16 բայթ = 128-bit (AES block size)
    /// Օգտագործվում է նույն բանալով տարբեր ciphertext ստանալու համար
    /// DEMO-ի համար ֆիքսված է
    /// </summary>
    private static readonly byte[] IV =
        Encoding.UTF8.GetBytes("ABCDEF1234567890");

    /// <summary>
    /// Encrypt մեթոդը ստանում է բաց տեքստ (plainText)
    /// և վերադարձնում է Base64 կոդավորված գաղտնագրված տեքստ
    /// </summary>
    public static string Encrypt(string plainText)
    {
        // Ստեղծում ենք AES ալգորիթմի օբյեկտ
        using var aes = Aes.Create();

        // Տեղադրում ենք գաղտնի բանալին
        aes.Key = Key;

        // Տեղադրում ենք Initialization Vector-ը
        aes.IV = IV;

        // Ստեղծում ենք encryptor օբյեկտ՝ AES-ի հիման վրա
        using var encryptor = aes.CreateEncryptor();

        // MemoryStream — տվյալները պահվում են RAM-ում
        using var ms = new MemoryStream();

        // CryptoStream — գրում ենք տվյալները արդեն գաղտնագրված վիճակում
        using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))

        // StreamWriter — թույլ է տալիս string գրել stream-ի մեջ
        using (var sw = new StreamWriter(cs))
        {
            // Գրում ենք բաց տեքստը (այստեղ էլ տեղի է ունենում գաղտնագրումը)
            sw.Write(plainText);
        }

        // Գաղտնագրված բայթերը վերածում ենք Base64 string-ի
        // որպեսզի հնարավոր լինի ուղարկել TCP-ով որպես տեքստ
        return Convert.ToBase64String(ms.ToArray());
    }

    /// <summary>
    /// Decrypt մեթոդը ստանում է Base64 կոդավորված
    /// գաղտնագրված տեքստ և վերադարձնում է բաց տեքստը
    /// </summary>
    public static string Decrypt(string cipherText)
    {
        // Ստեղծում ենք AES ալգորիթմի օբյեկտ
        using var aes = Aes.Create();

        // Տեղադրում ենք նույն գաղտնի բանալին
        aes.Key = Key;

        // Տեղադրում ենք նույն IV-ը (պարտադիր է, հակառակ դեպքում չի բացվի)
        aes.IV = IV;

        // Ստեղծում ենք decryptor օբյեկտ
        using var decryptor = aes.CreateDecryptor();

        // Base64 string-ը վերածում ենք բայթերի
        using var ms = new MemoryStream(Convert.FromBase64String(cipherText));

        // CryptoStream — կարդում ենք արդեն ապագաղտնագրված տվյալները
        using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);

        // StreamReader — կարդում ենք string ձևով
        using var sr = new StreamReader(cs);

        // Վերադարձնում ենք բաց տեքստը
        return sr.ReadToEnd();
    }
}
