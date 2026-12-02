#region license
//
// MXF - Myriadbits .NET MXF library. 
// Read MXF Files.
// Copyright (C) 2015 Myriadbits, Jochem Bakker
//
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program.  If not, see <http://www.gnu.org/licenses/>.
//
// For more information, contact me at: info@myriadbits.com
//
#endregion

using System;
using System.ComponentModel;
using Myriadbits.MXF.Identifiers;
using Myriadbits.MXF.KLV;

namespace Myriadbits.MXF
{
    [ULGroup("urn:smpte:ul:060e2b34.027f0101.0d010101.01018101")]
    public class MXFHEVCSubDescriptor : MXFSubDescriptor
    {
        private const string CATEGORYNAME = "HEVCSubDescriptor";

        private readonly UL constantBPictureFlag_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x03, 0x00, 0x00);
        private readonly UL codedContentKind_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x04, 0x00, 0x00);
        private readonly UL closedGOPIndicator_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x06, 0x00, 0x00);
        private readonly UL identicalGOPIndicator_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x07, 0x00, 0x00);
        private readonly UL maximumGOPSize_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x08, 0x00, 0x00);
        private readonly UL maximumBPictureCount_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x09, 0x00, 0x00);
        private readonly UL profile_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x0a, 0x00, 0x00);
        private readonly UL maximumBitRate_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x0b, 0x00, 0x00);
        private readonly UL profileConstraint_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x0c, 0x00, 0x00);
        private readonly UL level_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x0d, 0x00, 0x00);
        private readonly UL decodingDelay_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x0e, 0x00, 0x00);
        private readonly UL maximumRefFrames_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x0f, 0x00, 0x00);
        private readonly UL sequenceParameterSetFlag_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x10, 0x00, 0x00);
        private readonly UL pictureParameterSetFlag_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x11, 0x00, 0x00);
        private readonly UL tier_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x12, 0x00, 0x00);
        private readonly UL videoParameterSetFlag_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x13, 0x00, 0x00);
        private readonly UL averageBitRate_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x14, 0x00, 0x00);
        private readonly UL ctuSize_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x15, 0x00, 0x00);
        private readonly UL tileUniformSpacingFlag_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x16, 0x00, 0x00);
        private readonly UL tileColumnsMinus1_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x17, 0x00, 0x00);
        private readonly UL tileRowsMinus1_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x18, 0x00, 0x00);
        private readonly UL tileWidthMinus1_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x19, 0x00, 0x00);
        private readonly UL tileHeightMinus1_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x1a, 0x00, 0x00);
        private readonly UL numberOfPPSs_Key = new UL(0x06, 0x0e, 0x2b, 0x34, 0x01, 0x01, 0x01, 0x0e, 0x04, 0x01, 0x06, 0x06, 0x02, 0x1b, 0x00, 0x00);


        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.02030000")]
        public bool? HEVCConstantBPictureFlag { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.02040000")]
        public MXFHEVCCodedContentType? HEVCCodedContentKind { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.02060000")]
        public bool? HEVCClosedGOPIndicator { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.02070000")]
        public bool? HEVCIdenticalGOPIndicator { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.02080000")]
        public UInt16? HEVCMaximumGOPSize { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.02090000")]
        public UInt16? HEVCMaximumBPictureCount { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.020a0000")]
        public byte? HEVCProfile { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.020b0000")]
        public UInt32? HEVCMaximumBitRate { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.020c0000")]
        public UInt16? HEVCProfileConstraint { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.020d0000")]
        public byte? HEVCLevel { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.020e0000")]
        public byte? HEVCDecodingDelay { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.020f0000")]
        public byte? HEVCMaximumRefFrames { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.02100000")]
        public byte? HEVCSequenceParameterSetFlag { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.02110000")]
        public byte? HEVCPictureParameterSetFlag { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.02120000")]
        public byte? HEVCTier { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.02130000")]
        public byte? HEVCVideoParameterSetFlag { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.02140000")]
        public UInt32? HEVCAverageBitRate { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.02150000")]
        public byte? HEVCCTUSize { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.02160000")]
        public bool? HEVCTileUniformSpacingFlag { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.02170000")]
        public byte? HEVCTileColumnsMinus1 { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.02180000")]
        public byte? HEVCTileRowsMinus1 { get; set; }

        [Category(CATEGORYNAME)]
        [TypeConverter(typeof(UInt16ArrayConverter))]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.02190000")]
        public UInt16[] HEVCTileWidthMinus1 { get; set; }

        [Category(CATEGORYNAME)]
        [TypeConverter(typeof(UInt16ArrayConverter))]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.021a0000")]
        public UInt16[] HEVCTileHeightMinus1 { get; set; }

        [Category(CATEGORYNAME)]
        [ULElement("urn:smpte:ul:060e2b34.0101010e.04010606.021b0000")]
        public byte? HEVCNumberOfPPSs { get; set; }


        public MXFHEVCSubDescriptor(MXFPack pack) : base(pack, "HEVC SubDescriptor") { }

        /// <summary>
        /// Overridden method to process local tags
        /// </summary>
        /// <param name="localTag"></param>
        protected override bool ReadLocalTagValue(IKLVStreamReader reader, MXFLocalTag localTag)
        {
            if (localTag.AliasUID != null)
            {
                switch (localTag.AliasUID)
                {
                    case var _ when localTag.AliasUID == constantBPictureFlag_Key:
                        this.HEVCConstantBPictureFlag = reader.ReadBoolean();
                        localTag.Value = this.HEVCConstantBPictureFlag;
                        return true;
                    case var _ when localTag.AliasUID == codedContentKind_Key:
                        this.HEVCCodedContentKind = (MXFHEVCCodedContentType)reader.ReadByte();
                        localTag.Value = this.HEVCCodedContentKind;
                        return true;
                    case var _ when localTag.AliasUID == closedGOPIndicator_Key:
                        this.HEVCClosedGOPIndicator = reader.ReadBoolean();
                        localTag.Value = this.HEVCClosedGOPIndicator;
                        return true;
                    case var _ when localTag.AliasUID == identicalGOPIndicator_Key:
                        this.HEVCIdenticalGOPIndicator = reader.ReadBoolean();
                        localTag.Value = this.HEVCIdenticalGOPIndicator;
                        return true;
                    case var _ when localTag.AliasUID == maximumGOPSize_Key:
                        this.HEVCMaximumGOPSize = reader.ReadUInt16();
                        localTag.Value = this.HEVCMaximumGOPSize;
                        return true;
                    case var _ when localTag.AliasUID == maximumBPictureCount_Key:
                        this.HEVCMaximumBPictureCount = reader.ReadUInt16();
                        localTag.Value = this.HEVCMaximumBPictureCount;
                        return true;
                    case var _ when localTag.AliasUID == profile_Key:
                        this.HEVCProfile = reader.ReadByte();
                        localTag.Value = this.HEVCProfile;
                        return true;
                    case var _ when localTag.AliasUID == maximumBitRate_Key:
                        this.HEVCMaximumBitRate = reader.ReadUInt32();
                        localTag.Value = this.HEVCMaximumBitRate;
                        return true;
                    case var _ when localTag.AliasUID == profileConstraint_Key:
                        this.HEVCProfileConstraint = reader.ReadUInt16();
                        localTag.Value = this.HEVCProfileConstraint;
                        return true;
                    case var _ when localTag.AliasUID == level_Key:
                        this.HEVCLevel = reader.ReadByte();
                        localTag.Value = this.HEVCLevel;
                        return true;
                    case var _ when localTag.AliasUID == decodingDelay_Key:
                        this.HEVCDecodingDelay = reader.ReadByte();
                        localTag.Value = this.HEVCDecodingDelay;
                        return true;
                    case var _ when localTag.AliasUID == maximumRefFrames_Key:
                        this.HEVCMaximumRefFrames = reader.ReadByte();
                        localTag.Value = this.HEVCMaximumRefFrames;
                        return true;
                    case var _ when localTag.AliasUID == sequenceParameterSetFlag_Key:
                        this.HEVCSequenceParameterSetFlag = reader.ReadByte();
                        localTag.Value = this.HEVCSequenceParameterSetFlag;
                        return true;
                    case var _ when localTag.AliasUID == pictureParameterSetFlag_Key:
                        this.HEVCPictureParameterSetFlag = reader.ReadByte();
                        localTag.Value = this.HEVCPictureParameterSetFlag;
                        return true;
                    case var _ when localTag.AliasUID == tier_Key:
                        this.HEVCTier = reader.ReadByte();
                        localTag.Value = this.HEVCTier;
                        return true;
                    case var _ when localTag.AliasUID == videoParameterSetFlag_Key:
                        this.HEVCVideoParameterSetFlag = reader.ReadByte();
                        localTag.Value = this.HEVCVideoParameterSetFlag;
                        return true;
                    case var _ when localTag.AliasUID == averageBitRate_Key:
                        this.HEVCAverageBitRate = reader.ReadUInt32();
                        localTag.Value = this.HEVCAverageBitRate;
                        return true;
                    case var _ when localTag.AliasUID == ctuSize_Key:
                        this.HEVCCTUSize = reader.ReadByte();
                        localTag.Value = this.HEVCCTUSize;
                        return true;
                    case var _ when localTag.AliasUID == tileUniformSpacingFlag_Key:
                        this.HEVCTileUniformSpacingFlag = reader.ReadBoolean();
                        localTag.Value = this.HEVCTileUniformSpacingFlag;
                        return true;
                    case var _ when localTag.AliasUID == tileColumnsMinus1_Key:
                        this.HEVCTileColumnsMinus1 = reader.ReadByte();
                        localTag.Value = this.HEVCTileColumnsMinus1;
                        return true;
                    case var _ when localTag.AliasUID == tileRowsMinus1_Key:
                        this.HEVCTileRowsMinus1 = reader.ReadByte();
                        localTag.Value = this.HEVCTileRowsMinus1;
                        return true;
                    case var _ when localTag.AliasUID == tileWidthMinus1_Key:
                        this.HEVCTileWidthMinus1 = ReadUInt16Array(reader, localTag);
                        localTag.Value = this.HEVCTileWidthMinus1;
                        return true;
                    case var _ when localTag.AliasUID == tileHeightMinus1_Key:
                        this.HEVCTileHeightMinus1 = ReadUInt16Array(reader, localTag);
                        localTag.Value = this.HEVCTileHeightMinus1;
                        return true;
                    case var _ when localTag.AliasUID == numberOfPPSs_Key:
                        this.HEVCNumberOfPPSs = reader.ReadByte();
                        localTag.Value = this.HEVCNumberOfPPSs;
                        return true;
                }
            }
            return base.ReadLocalTagValue(reader, localTag);
        }

        private static UInt16[] ReadUInt16Array(IKLVStreamReader reader, MXFLocalTag localTag)
        {
            if (localTag.Length.Value < 8)
            {
                throw new System.IO.InvalidDataException($"Invalid UInt16Array length {localTag.Length.Value} for tag {localTag.AliasUID}.");
            }

            UInt32 count = reader.ReadUInt32();
            UInt32 itemLength = reader.ReadUInt32();

            if (itemLength != sizeof(UInt16))
            {
                throw new System.IO.InvalidDataException($"Expected UInt16Array item length {sizeof(UInt16)}, got {itemLength} for tag {localTag.AliasUID}.");
            }

            if ((ulong)count * itemLength > (ulong)(localTag.Length.Value - 8))
            {
                throw new System.IO.InvalidDataException($"UInt16Array payload ({count} * {itemLength} bytes) exceeds tag length {localTag.Length.Value} for tag {localTag.AliasUID}.");
            }

            return reader.ReadArray(reader.ReadUInt16, count);
        }
    }
}
