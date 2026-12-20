using System;
using Yarhl.IO;

namespace YakuzaDataTypes.Scenario
{
    public class ScenarioPropertyAuthName : ScenarioProperty
    {
        public int Unknown;

        public string JapaneseName;
        public string ChineseName;
        public string EnglishName;

        internal override void Read(DataReader reader)
        {
            JapaneseName = reader.ReadStringPointer();
            ChineseName = reader.ReadStringPointer();
            Unknown = reader.ReadInt32();
            EnglishName = reader.ReadStringPointer();

            if (JapaneseName == null)
                JapaneseName = "";

            if (ChineseName == null)
                ChineseName = "";

            if (EnglishName == null)
                EnglishName = "";
        }

        internal override void Write(DataWriter writer, StringTable stringTable)
        {
            base.Write(writer, stringTable);

            writer.Write((int)stringTable.Write(JapaneseName));
            writer.Write((int)stringTable.Write(ChineseName));
            writer.Write(Unknown);
            writer.Write((int)stringTable.Write(EnglishName));
        }

        internal override int GetSize()
        {
            return 16;
        }
    }
}
