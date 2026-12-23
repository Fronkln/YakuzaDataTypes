using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using Yarhl.IO;

namespace YakuzaDataTypes.MSG
{
    public class Msg
    {
        public Game Game;

        public ushort Flags;
        public byte Type;

        public List<MsgGroup> Groups = new List<MsgGroup>();
        public List<MsgPositionData> Positions = new List<MsgPositionData>();

        public byte[] UnkSection;

        public static ushort GetIDForPropType(string propName, Game game)
        {
            return Convert.ToUInt16(Enum.Parse(GetPropertyEnum(game), propName));
        }


        private static Type GetPropertyEnum(Game game)
        {
            if (game == Game.Y0 || game == Game.YK1 || game == Game.Ishin)
                return typeof(MsgPropTypeY0);
            if (game == Game.Y5)
                return typeof(MsgPropTypeY5);
            return typeof(MsgPropTypeUnknown);
        }

        private static string GetPropertyName(ushort type, Game game)
        {
            Type enumType = GetPropertyEnum(game);
            return Enum.GetName(enumType, enumType == typeof(MsgPropTypeUnknown) ? (object)(int)type : (short)type);
        }

        private static MsgProp CreateProperty(string name)
        {
            switch (name)
            {
                case "Start":
                    return new MsgPropStart();
                case "DialogueSettings":
                    return new MsgPropDialogueSettings();
                case "Choice":
                    return new MsgPropChoice();
                case "ScenarioBranching":
                    return new MsgPropScenarioBranching();
                case "ChoiceBranching":
                    return new MsgPropBranching();
                case "ChoiceBranching2":
                    return new MsgPropBranching();
                case "UnknownBranching":
                    return new MsgPropBranching();
                case "SpeechPause":
                    return new MsgPropSpeechPause();
                case "SetSpeaker":
                    return new MsgPropSetSpeaker();
                case "SetWindowType":
                    return new MsgPropSetWindowType();
                case "SpecialCommand":
                    return new MsgPropSpecialCommand();
                case "PlayHAct":
                    return new MsgPropPlayHAct();
                case "UnknownPropWithString2":
                    return new MsgPropUnknownPropWString2();
                case "PlayActionSetAnimation":
                    return new MsgPropPlayActionSetAnimation();
                case "PlayAnimationLoop":
                    return new MsgPropPlayAnimationLoop();
                case "SetIdleAnimation":
                    return new MsgPropSetIdleAnimation();
                case "SetVisibility":
                    return new MsgPropSetVisibility();
                case "PlayAnimation":
                case "PlayAnimationRelated":
                    return new MsgPropPlayAnimation();
                case "MoveToEntity":
                    return new MsgPropMoveToEntityY0();
                case "MoveSpeedOverride":
                    return new MsgPropMoveSpeedOverride();
                case "FaceEntity":
                    return new MsgPropFaceEntity();
                case "Reactor":
                    return new MsgPropReactor();
                case "FaceExpression":
                    return new MsgPropFaceExpression();
                case "PropertyDelay":
                    return new MsgPropPropertyDelay();
                case "CameraParam":
                    return new MsgPropCameraParam();
                case "TeleportToEntity":
                    return new MsgPropTeleportToEntity();
                case "TeleportToMsgCoordinate":
                    return new MsgPropTeleportToCoordinate();
                case "ScreenFadeIn":
                    return new MsgPropScreenFadeIn();
                case "ScreenFadeOut":
                    return new MsgPropScreenFadeOut();
                case "PlayBgm":
                    return new MsgPropPlayBGM();
                case "TalkVoice":
                    return new MsgPropTalkVoice();
                case "PlayDialogueSound":
                    return new MsgPropPlayDialogueSound();
                case "CharacterSpeech":
                    return new MsgPropCharacterSpeech();
                default:
                    return new MsgProp();
            }
        }

        public static MsgProp ReadProperty(DataReader reader, Game game, string[] strings)
        {
            ushort type = reader.ReadUInt16();
            string name = GetPropertyName(type, game);

            MsgProp msgProp = CreateProperty(name);
            msgProp.PropType = type;

            long propDataEnd = reader.Stream.Position + 14;
            msgProp.ReadData(reader, strings, game > Game.Y5);
            long end = reader.Stream.Position;

            if (end < propDataEnd)
                msgProp.UnreadData = reader.ReadBytes((int)(propDataEnd - end));
            else if (end > propDataEnd)
                throw new Exception($"Property overread by {end - propDataEnd} bytes: " + name);

            return msgProp;
        }

        public static void WritePropertyStrings(DataWriter writer, MsgProp property, StringTableIndexed table)
        {
            property.ResetWriteStringIndices();
            property.WriteStrings(writer, table);
        }

        public static void WriteProperty(DataWriter writer, MsgProp property, Game game,
            MsgGroup parentGroup = null, MsgEvent parentEvent = null)
        {
            long start = writer.Stream.Position;
            writer.Write(property.PropType);
            property.WriteData(parentGroup, parentEvent, writer, game > Game.Y5);
            if (property.UnreadData != null)
                writer.Write(property.UnreadData);

            if (writer.Stream.Position - start != 16)
                throw new InvalidDataException($"MSG property 0x{property.PropType:X4} must occupy 16 bytes.");
        }

        public static Msg Read(string path, Game game)
        {
            if (!File.Exists(path))
                return null;

            return Read(File.ReadAllBytes(path), game);
        }

        public static Msg Read(byte[] buffer, Game game)
        {
            DataStream readStream = DataStreamFactory.FromArray(buffer, 0, buffer.Length);
            DataReader reader = new DataReader(readStream) { Endianness = EndiannessMode.BigEndian, DefaultEncoding = Encoding.UTF8 };

            Msg msg = new Msg();
            msg.Game = game;
            msg.Flags = reader.ReadUInt16();
            msg.Type = reader.ReadByte();
            byte GroupsCount = reader.ReadByte();
            int groupsPtr = reader.ReadInt32();

            int unk1Ptr = reader.ReadInt32();
            int unk1Count = reader.ReadUInt16();

            int strCount = reader.ReadInt16();
            int strPointer = reader.ReadInt32();

            uint faceAnimationTablePtr = reader.ReadUInt32();

            string[] strings = StringTable.Read(reader, strPointer, strCount);

            reader.Stream.Seek(groupsPtr);

            for (int i = 0; i < GroupsCount; i++)
            {
                MsgGroup group = new MsgGroup();

                int pad = reader.ReadInt32();
                int offset = reader.ReadInt32();
                short eventCount = reader.ReadInt16();

                group.Flag1 = reader.ReadInt16();
                group.Flag2 = reader.ReadInt32();

                if (pad != 0)
                    throw new NotImplementedException();

                reader.Stream.RunInPosition(delegate
                {
                    for (int k = 0; k < eventCount; k++)
                    {
                        MsgEvent mEvent = new MsgEvent();
                        int strLen = reader.ReadInt16();
                        int propCount = reader.ReadByte();
                        int padE = reader.ReadByte();
                        int strOffset = reader.ReadInt32();
                        int propOffset = reader.ReadInt32();

                        //Strlen is misleading, it didnt read the morning glory line fully on c06fe Y5, really odd.
                        //So im just gonna read it until the end with no fixed length
                        if (strLen != 0)
                            reader.Stream.RunInPosition(delegate { mEvent.Value = reader.ReadString(); }, strOffset, SeekMode.Start);

                        if (propCount != 0)
                        {
                            reader.Stream.RunInPosition(delegate
                            {

                                for (int j = 0; j < propCount; j++)
                                {
                                    MsgProp msgProp = ReadProperty(reader, game, strings);
                                    mEvent.Properties.Add(msgProp);

                                }
                            }, propOffset);
                        }

                        group.Events.Add(mEvent);
                    }
                }, offset, SeekMode.Start);

                msg.Groups.Add(group);
            }
            

            msg.ReadFaceAnimations(reader, faceAnimationTablePtr);
            reader.Stream.Seek(unk1Ptr);

            for (int i = 0; i < unk1Count; i++)
            {
                MsgPositionData data = new MsgPositionData();
                data.Position.x = reader.ReadSingle();
                data.Position.y = reader.ReadSingle();
                data.Position.z = reader.ReadSingle();
                data.Angle = reader.ReadInt32();

                msg.Positions.Add(data);
            }


            foreach(var group in msg.Groups)
            {
                foreach (var msgEvent in group.Events)
                    foreach (var msgProp in msgEvent.Properties)
                        msgProp.PostRead(group, msgEvent);
            }

            return msg;
        }
        

        private void ReadFaceAnimations(DataReader reader, uint sectionOffset)
        {
            long fileEnd = reader.Stream.Length;
            
            if (sectionOffset < 24 || sectionOffset >= fileEnd)
                return;

            reader.Stream.Position = sectionOffset;
            uint groupCount = reader.ReadUInt32();
            long sectionEnd = (long)sectionOffset + reader.ReadUInt32();
            long groupDirectory = (long)sectionOffset + headerSize;
            long groupDirectoryEnd = groupDirectory + 4L * groupCount;
            
            if (sectionEnd > fileEnd || groupDirectoryEnd > sectionEnd)
                return;

            for (int groupIndex = 0; groupIndex < Groups.Count && groupIndex < groupCount; groupIndex++)
            {
                reader.Stream.Position = groupDirectory + 4L * groupIndex;
               
                long groupStart = (long)sectionOffset + reader.ReadUInt32();
                
                if (groupStart < groupDirectoryEnd || groupStart + headerSize > sectionEnd)
                    continue;

                reader.Stream.Position = groupStart;
                
                uint pageCount = reader.ReadUInt32();
                long pageDirectory = groupStart + headerSize;
                long pageDirectoryEnd = pageDirectory + 4L * pageCount;
                
                if (pageDirectoryEnd > sectionEnd)
                    continue;

                List<MsgEvent> events = Groups[groupIndex].Events;
                
                for (int pageIndex = 0; pageIndex < events.Count && pageIndex < pageCount; pageIndex++)
                {
                    reader.Stream.Position = pageDirectory + 4L * pageIndex;
                    long pageStart = (long)sectionOffset + reader.ReadUInt32();
                    
                    if (pageStart < pageDirectoryEnd || pageStart + headerSize > sectionEnd)
                        continue;

                    reader.Stream.Position = pageStart;
                    events[pageIndex].FaceAnimation = MsgFaceAnimationChunk.Read(reader, sectionEnd);
                }
            }
        }

        public static void Write(Msg msg, string filePath)
        {
            DataWriter writer = new DataWriter(new DataStream()) { Endianness = EndiannessMode.BigEndian, DefaultEncoding = Encoding.UTF8 };
            writer.Write(msg.Flags);
            writer.Write(msg.Type);

            if (msg.Groups.Count >= byte.MaxValue + 1)
                throw new Exception("More than 256 groups");

            writer.Write((byte)msg.Groups.Count);
            long pointersStart = writer.Stream.Position;
            writer.WriteTimes(0, 20);

            long groupsStart = writer.Stream.Position;

            writer.WriteTimes(0, msg.Groups.Count * 16);

            Dictionary<MsgGroup, long> eventsPtr = new Dictionary<MsgGroup, long>();
            Dictionary<MsgEvent, long> propertiesPtr = new Dictionary<MsgEvent, long>();

            foreach (MsgGroup group in msg.Groups)
            {
                long eventsStart = writer.Stream.Position;
                eventsPtr[group] = eventsStart;
                writer.WriteTimes(0, group.Events.Count * 12);
            }

            foreach (MsgGroup group in msg.Groups)
            {
                foreach (MsgEvent mEvent in group.Events)
                {
                    long propertiesStart = writer.Stream.Position;
                    propertiesPtr[mEvent] = propertiesStart;

                    writer.WriteTimes(0, mEvent.Properties.Count * 16);
                }
            }

            StringTable subStringTable = new StringTable(writer, writer.Stream.Position);

            writer.Stream.Position = groupsStart;

            foreach (MsgGroup group in msg.Groups)
            {
                writer.Write(0);
                writer.Write((int)eventsPtr[group]);
                writer.Write((ushort)group.Events.Count);
                writer.Write(group.Flag1);
                writer.Write(group.Flag2);

                writer.Stream.RunInPosition(delegate
                {
                    foreach (MsgEvent mEvent in group.Events)
                    {
                        writer.Write((!string.IsNullOrEmpty(mEvent.Value) ? (ushort)mEvent.Value.Length : (ushort)0));
                        writer.Write((byte)mEvent.Properties.Count);
                        writer.Write((byte)0);
                        writer.Write((int)subStringTable.Write(mEvent.Value));
                        writer.Write((int)propertiesPtr[mEvent]);
                    }

                }, eventsPtr[group], SeekMode.Start);

            }

            writer.Stream.Position = subStringTable.Position;

            long positionsStart = writer.Stream.Position;

            foreach (var pos in msg.Positions)
            {
                writer.Write(pos.Position.x);
                writer.Write(pos.Position.y);
                writer.Write(pos.Position.z);
                writer.Write(pos.Angle);
            }

            long stringPointerStart = writer.Stream.Position;
            List<string> strings = msg.GetStrings();

            //only used for count only. lol
            writer.WriteTimes(0, strings.Count * 4);

            StringTableIndexed indexedTable = new StringTableIndexed(writer, writer.Stream.Position);

            Dictionary<MsgProp, MsgGroup> propGroupParents = new Dictionary<MsgProp, MsgGroup>();

            foreach (var group in msg.Groups)
            {
                foreach (var mevent in group.Events)
                {
                    foreach (var prop in mevent.Properties)
                    {
                        propGroupParents[prop] = group;
                        WritePropertyStrings(writer, prop, indexedTable);
                    }
                }
            }

            writer.Stream.Position = stringPointerStart;

            foreach (long pos in indexedTable.TablePositions)
            {
                writer.Write((int)pos);
            }

            foreach (var kv in propertiesPtr)
            {
                writer.Stream.Position = kv.Value;

                foreach (var prop in kv.Key.Properties)
                {
                    WriteProperty(writer, prop, msg.Game, propGroupParents[prop], kv.Key);
                }
            }



            long unkSectionPtr = writer.Stream.Length;

            writer.Stream.Position = unkSectionPtr;

            if (msg.UnkSection != null && msg.UnkSection.Length > 0)
                writer.Write(msg.UnkSection);

            writer.Stream.Position = pointersStart;
            writer.Write((int)groupsStart);
            writer.Write((int)positionsStart);
            writer.Write((ushort)msg.Positions.Count);
            writer.Write((ushort)strings.Count);
            writer.Write((int)stringPointerStart);

            if (msg.UnkSection != null && msg.UnkSection.Length > 0)
                writer.Write((int)unkSectionPtr);
            else
                writer.Write(0);

            long opos = writer.Stream.Position;
            writer.Stream.Position = 0;

            byte[] buf = new byte[writer.Stream.Length];
            writer.Stream.Read(buf, 0, buf.Length);

            writer.Stream.Position = opos;

            File.WriteAllBytes(filePath, buf);
        }

        internal List<string> GetStrings()
        {
            List<string> strings = new List<string>();

            foreach (var group in Groups)
            {
                foreach (var mevent in group.Events)
                {
                    foreach (var prop in mevent.Properties)
                    {
                        List<string> validStrings = prop.GetStrings().Where(x => x != "(NULL)").Distinct().ToList();

                        foreach (string str in validStrings)
                            if (!strings.Contains(str))
                                strings.Add(str);
                    }
                }
            }

            return strings;
        }
    }
}
