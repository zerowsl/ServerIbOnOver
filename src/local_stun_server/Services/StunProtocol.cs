using StunService.Models;
using System.Buffers.Binary;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace StunService.Services;

public class StunProtocol
{
    public const int StunHeaderSize = 20;
    public const int MagicCookie = 0x2112A442;
    public const int AttributeHeaderSize = 4;
    public const int XorMappedAddressSize = 8;
    public const int MappedAddressSize = 8;
    
    public byte[] Encode(StunMessage message)
    {
        using var ms = new MemoryStream();
        using var writer = new BinaryWriter(ms);

        writer.Write(BinaryPrimitives.ReverseEndianness((ushort)message.Type));
        
        writer.Write((ushort)0);
        
        writer.Write(BinaryPrimitives.ReverseEndianness(MagicCookie));
        
        writer.Write(message.TransactionId);

        foreach (var attr in message.Attributes)
        {
            WriteAttribute(writer, attr);
        }

        var length = (ushort)(ms.Length - StunHeaderSize);
        ms.Seek(2, SeekOrigin.Begin);
        writer.Write(BinaryPrimitives.ReverseEndianness(length));

        return ms.ToArray();
    }

    public StunMessage Decode(byte[] data)
    {
        if (data.Length < StunHeaderSize)
            throw new ArgumentException("Invalid STUN message: too short");

        using var ms = new MemoryStream(data);
        using var reader = new BinaryReader(ms);

        var message = new StunMessage
        {
            Type = (StunMessageType)BinaryPrimitives.ReverseEndianness(reader.ReadUInt16())
        };

        var length = BinaryPrimitives.ReverseEndianness(reader.ReadUInt16());
        
        var magicCookie = BinaryPrimitives.ReverseEndianness(reader.ReadUInt32());
        if (magicCookie != MagicCookie)
            throw new ArgumentException("Invalid STUN message: wrong magic cookie");

        message.TransactionId = reader.ReadBytes(12);

        var bytesRead = 0;
        while (bytesRead < length)
        {
            var attr = ReadAttribute(reader);
            message.Attributes.Add(attr);
            bytesRead += AttributeHeaderSize + attr.Value.Length;
            
            var padding = (4 - (attr.Value.Length % 4)) % 4;
            if (padding > 0)
            {
                reader.ReadBytes(padding);
                bytesRead += padding;
            }
        }

        return message;
    }

    private void WriteAttribute(BinaryWriter writer, StunAttribute attr)
    {
        writer.Write(BinaryPrimitives.ReverseEndianness((ushort)attr.Type));
        
        writer.Write(BinaryPrimitives.ReverseEndianness((ushort)attr.Value.Length));
        
        writer.Write(attr.Value);
        
        var padding = (4 - (attr.Value.Length % 4)) % 4;
        if (padding > 0)
            writer.Write(new byte[padding]);
    }

    private StunAttribute ReadAttribute(BinaryReader reader)
    {
        var attr = new StunAttribute
        {
            Type = (StunAttributeType)BinaryPrimitives.ReverseEndianness(reader.ReadUInt16()),
            Value = reader.ReadBytes(BinaryPrimitives.ReverseEndianness(reader.ReadUInt16()))
        };
        return attr;
    }

    public StunAttribute CreateXorMappedAddress(IPEndPoint endpoint, byte[] transactionId)
    {
        var attr = new StunAttribute
        {
            Type = StunAttributeType.XorMappedAddress,
            Value = new byte[XorMappedAddressSize]
        };

        attr.Value[0] = 0;
        
        attr.Value[1] = 0x01;

        var port = (ushort)endpoint.Port;
        var xorPort = (ushort)(port ^ (MagicCookie >> 16));
        BinaryPrimitives.WriteUInt16BigEndian(attr.Value.AsSpan(2), xorPort);

        var addressBytes = endpoint.Address.GetAddressBytes();
        var magicCookieBytes = BitConverter.GetBytes(BinaryPrimitives.ReverseEndianness(MagicCookie));
        
        for (int i = 0; i < 4; i++)
            attr.Value[4 + i] = (byte)(addressBytes[i] ^ magicCookieBytes[i]);

        return attr;
    }

    public StunAttribute CreateMappedAddress(IPEndPoint endpoint)
    {
        var attr = new StunAttribute
        {
            Type = StunAttributeType.MappedAddress,
            Value = new byte[MappedAddressSize]
        };

        attr.Value[0] = 0;
        
        attr.Value[1] = 0x01;

        BinaryPrimitives.WriteUInt16BigEndian(attr.Value.AsSpan(2), (ushort)endpoint.Port);

        var addressBytes = endpoint.Address.GetAddressBytes();
        Array.Copy(addressBytes, 0, attr.Value, 4, 4);

        return attr;
    }

    public StunAttribute CreateErrorCode(int code, string reason)
    {
        var attr = new StunAttribute
        {
            Type = StunAttributeType.ErrorCode,
            Value = new byte[4 + Encoding.UTF8.GetByteCount(reason)]
        };

        attr.Value[0] = 0;
        attr.Value[1] = 0;
        
        var errorClass = (byte)(code / 100);
        var errorNumber = (byte)(code % 100);
        attr.Value[2] = (byte)(errorClass & 0x07);
        attr.Value[3] = errorNumber;

        var reasonBytes = Encoding.UTF8.GetBytes(reason);
        Array.Copy(reasonBytes, 0, attr.Value, 4, reasonBytes.Length);

        return attr;
    }

    public StunAttribute CreateSoftwareAttribute(string software)
    {
        return new StunAttribute
        {
            Type = StunAttributeType.Software,
            Value = Encoding.UTF8.GetBytes(software)
        };
    }

    public StunAttribute CreateFingerprint(byte[] message)
    {
        var fingerprint = new StunAttribute
        {
            Type = StunAttributeType.Fingerprint,
            Value = new byte[4]
        };

        var crc32 = ComputeCrc32(message.AsSpan(0, message.Length - 8));
        BinaryPrimitives.WriteUInt32BigEndian(fingerprint.Value.AsSpan(), crc32 ^ 0x5354554E);

        return fingerprint;
    }

    private uint ComputeCrc32(ReadOnlySpan<byte> data)
    {
        uint crc = 0xFFFFFFFF;
        for (int i = 0; i < data.Length; i++)
        {
            crc ^= data[i];
            for (int j = 0; j < 8; j++)
            {
                crc = (crc >> 1) ^ (0xEDB88320 & (uint)(-(int)(crc & 1)));
            }
        }
        return ~crc;
    }
}