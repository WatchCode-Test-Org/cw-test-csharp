using System.Security.Cryptography;

namespace Qa;

public static class CryptoUse
{
    public static void Strong()
    {
        var key = RandomNumberGenerator.GetBytes(32);
        using var gcm = new AesGcm(key); // @cbom AES-256-GCM
        using var rsa = RSA.Create(3072); // @cbom RSA-3072
    }

    public static void Weak(byte[] data)
    {
        using var ecb = Aes.Create(); // @cbom AES-128-ECB
        ecb.KeySize = 128;
        ecb.Mode = CipherMode.ECB;
        using var tdes = TripleDES.Create(); // @cbom 3DES-CBC
        using var md5 = MD5.Create(); // @cbom MD5
        SHA1.HashData(data); // @cbom SHA-1
        using var rsa = RSA.Create(1024); // @cbom RSA-1024
    }

    public static void Other(byte[] key, string password)
    {
        using var ec = ECDsa.Create(ECCurve.NamedCurves.nistP256); // @cbom ECDSA-P-256
        using var mac = new HMACSHA256(key); // @cbom HMAC-SHA-256
        using var kdf = new Rfc2898DeriveBytes(password, key, 1000, HashAlgorithmName.SHA256); // @cbom PBKDF2-SHA-256
    }
}
