using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Xml;

namespace kartDriverDispParam.bin_Editor
{
    public partial class Form1 : Form
    {
        private string EULA = "Copyright © 2025 AVS (Atlas Vryzas Software)\n\nPermission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the \"Software\"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:\n\nThe above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.\n\nTHE SOFTWARE IS PROVIDED \"AS IS\", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.";
        private string assemblyVersion = "v1.0.0.0";
        private kartDriverDispParamHeaderInfo kartDriverDispParamHeader = new kartDriverDispParamHeaderInfo();
        private kartDriverDispParamEntryInfo kartDriverDispParamEntry = new kartDriverDispParamEntryInfo();
        private List<List<float[]>> kartDriverDispParamFloats;
        private string filePath;

        public Form1()
        {
            InitializeComponent();
        }

        public class kartDriverDispParamHeaderInfo
        {
            [Category("File Information"), DisplayName("\u200BNumber of vehicles")]
            [RefreshProperties(RefreshProperties.All)]
            [ReadOnly(true)]
            public int kartDriverDispParamNrVehicles { get; set; }

            [Category("File Information"), DisplayName("Number of characters")]
            [RefreshProperties(RefreshProperties.All)]
            [ReadOnly(true)]
            public int kartDriverDispParamNrCharacters { get; set; }
        }

        public class kartDriverDispParamEntryInfo
        {
            [Category("\u200BCharacter Position"), DisplayName("Y Position")]
            [RefreshProperties(RefreshProperties.All)]
            [ReadOnly(false)]
            public float kartDriverDispParamCharacterYPos { get; set; }

            [Category("\u200BCharacter Position"), DisplayName("Z Position")]
            [RefreshProperties(RefreshProperties.All)]
            [ReadOnly(false)]
            public float kartDriverDispParamCharacterZPos { get; set; }

            [Category("Bone Floats"), DisplayName("Float #1")]
            [RefreshProperties(RefreshProperties.All)]
            [ReadOnly(false)]
            public float kartDriverDispParamBoneFloat1 { get; set; }

            [Category("Bone Floats"), DisplayName("Float #2")]
            [RefreshProperties(RefreshProperties.All)]
            [ReadOnly(false)]
            public float kartDriverDispParamBoneFloat2 { get; set; }

            [Category("Bone Floats"), DisplayName("Float #3")]
            [RefreshProperties(RefreshProperties.All)]
            [ReadOnly(false)]
            public float kartDriverDispParamBoneFloat3 { get; set; }

            [Category("Bone Floats"), DisplayName("Float #4")]
            [RefreshProperties(RefreshProperties.All)]
            [ReadOnly(false)]
            public float kartDriverDispParamBoneFloat4 { get; set; }

            [Category("Bone Floats"), DisplayName("Float #5")]
            [RefreshProperties(RefreshProperties.All)]
            [ReadOnly(false)]
            public float kartDriverDispParamBoneFloat5 { get; set; }

            [Category("Bone Floats"), DisplayName("Float #6")]
            [RefreshProperties(RefreshProperties.All)]
            [ReadOnly(false)]
            public float kartDriverDispParamBoneFloat6 { get; set; }

            [Category("Bone Floats"), DisplayName("Float #7")]
            [RefreshProperties(RefreshProperties.All)]
            [ReadOnly(false)]
            public float kartDriverDispParamBoneFloat7 { get; set; }

            [Category("Bone Floats"), DisplayName("Float #8")]
            [RefreshProperties(RefreshProperties.All)]
            [ReadOnly(false)]
            public float kartDriverDispParamBoneFloat8 { get; set; }

            [Category("Bone Floats"), DisplayName("Float #9")]
            [RefreshProperties(RefreshProperties.All)]
            [ReadOnly(false)]
            public float kartDriverDispParamBoneFloat9 { get; set; }

            [Category("Bone Floats"), DisplayName("Float #10")]
            [RefreshProperties(RefreshProperties.All)]
            [ReadOnly(false)]
            public float kartDriverDispParamBoneFloat10 { get; set; }

            [Category("Bone Floats"), DisplayName("Float #11")]
            [RefreshProperties(RefreshProperties.All)]
            [ReadOnly(false)]
            public float kartDriverDispParamBoneFloat11 { get; set; }

            [Category("Bone Floats"), DisplayName("Float #12")]
            [RefreshProperties(RefreshProperties.All)]
            [ReadOnly(false)]
            public float kartDriverDispParamBoneFloat12 { get; set; }
        }

        private string[] vehicles = new string[]
        {
            "Standard Kart S",
            "Standard Kart M",
            "Standard Kart L",
            "Booster Seat",
            "Classic Dragster",
            "Offroader",
            "Mini Beast",
            "Wild Wing",
            "Flame Flyer",
            "Cheep Charger",
            "Super Blooper",
            "Piranha Prowler",
            "Tiny Titan",
            "Daytripper",
            "Jetsetter",
            "Blue Falcon",
            "Sprinter",
            "Honeycoupe",
            "Standard Bike S",
            "Standard Bike M",
            "Standard Bike L",
            "Bullet Bike",
            "Mach Bike",
            "Flame Runner",
            "Bit Bike",
            "Sugarscoot",
            "Wario Bike",
            "Quacker",
            "Zip Zip",
            "Shooting Star",
            "Magikruiser",
            "Sneakster",
            "Spear",
            "Jet Bubble",
            "Dolphin Dasher",
            "Phantom"
        };

        private string[] characters = new string[]
        {
            "Mario",
            "Baby Peach",
            "Waluigi",
            "Bowser",
            "Baby Daisy",
            "Dry Bones",
            "Baby Mario",
            "Luigi",
            "Toad",
            "Donkey Kong",
            "Yoshi",
            "Wario",
            "Baby Luigi",
            "Toadette",
            "Koopa Troopa",
            "Daisy",
            "Peach",
            "Birdo",
            "Diddy Kong",
            "King Boo",
            "Bowser Jr.",
            "Dry Bowser",
            "Funky Kong",
            "Rosalina",
            "Small Mii Outift A (Male)",
            "Small Mii Outfit A (Female)",
            "Small Mii Outfit B (Male)",
            "Small Mii Outfit B (Female)",
            "Small Mii Outfit C (Male)",
            "Small Mii Outfit C (Female)",
            "Medium Mii Outfit A (Male)",
            "Medium Mii Outfit A (Female)",
            "Medium Mii Outfit B (Male)",
            "Medium Mii Outfit B (Female)",
            "Medium Mii Outfit C (Male)",
            "Medium Mii Outfit C (Female)",
            "Large Mii Outfit A (Male)",
            "Large Mii Outfit A (Female)",
            "Large Mii Outfit B (Male)",
            "Large Mii Outfit B (Female)",
            "Large Mii Outfit C (Male)",
            "Large Mii Outfit C (Female)",
            "Medium Mii",
            "Small Mii",
            "Large Mii",
            "Peach Menu",
            "Daisy Menu",
            "Rosalina Menu"
        };

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "kartDriverDispParam.bin files (*.bin)|*.bin";
            if (open.ShowDialog() == DialogResult.OK)
                OpenFile(open.FileName);
        }

        public void OpenFile(string fileName)
        {
            this.treeView1.Nodes[0].ContextMenuStrip = null;
            this.treeView1.Nodes[0].Nodes.Clear();
            this.propertyGrid1.SelectedObject = null;
            this.saveToolStripMenuItem.Enabled = false;
            this.saveAsToolStripMenuItem.Enabled = false;
            EndianReader reader = new EndianReader(new MemoryStream(File.ReadAllBytes(fileName)), Endianness.BigEndian);
            int nrVehicles = reader.ReadInt32();
            if (nrVehicles < 1)
                throw new Exception("Invalid file: NrVehicles = " + nrVehicles.ToString());
            this.kartDriverDispParamHeader.kartDriverDispParamNrVehicles = nrVehicles;

            int nrCharacters = reader.ReadInt32();
            if (nrCharacters < 1)
                throw new Exception("Invalid file: NrCharacters = " + nrCharacters.ToString());
            this.kartDriverDispParamHeader.kartDriverDispParamNrCharacters = nrCharacters;

            if (reader.StreamLength != nrCharacters * nrVehicles * 56 + 8)
                throw new Exception("Invalid file: this is not a kartDriverDispParam.bin file or it has been corrupted");

            this.kartDriverDispParamFloats = new List<List<float[]>>();
            for (int i = 0; i < nrVehicles; i++)
            {
                if (i < this.vehicles.Length)
                    this.treeView1.Nodes[0].Nodes.Add(this.vehicles[i]);
                else
                    this.treeView1.Nodes[0].Nodes.Add("Vehicle #" + (i + 1).ToString());

                List<float[]> comboFloats = new List<float[]>();
                for (int j = 0; j < nrCharacters; j++)
                {
                    if (j < this.characters.Length)
                        this.treeView1.Nodes[0].Nodes[i].Nodes.Add(this.characters[j]);
                    else
                        this.treeView1.Nodes[0].Nodes[i].Nodes.Add("Character #" + (j + 1).ToString());

                    float[] floatValues = reader.ReadFloats(14);
                    comboFloats.Add(floatValues);
                    this.treeView1.Nodes[0].Nodes[i].Nodes[j].ContextMenuStrip = this.contextMenuStripCharacter;
                }

                this.kartDriverDispParamFloats.Add(comboFloats);
                this.treeView1.Nodes[0].Nodes[i].ContextMenuStrip = this.contextMenuStripVehicle;
            }

            reader.Close();
            this.treeView1.Nodes[0].ContextMenuStrip = this.contextMenuStripMain;
            this.propertyGrid1.SelectedObject = this.kartDriverDispParamHeader;
            this.propertyGrid1.ExpandAllGridItems();
            this.saveToolStripMenuItem.Enabled = true;
            this.saveAsToolStripMenuItem.Enabled = true;
            this.treeView1.Nodes[0].Expand();
            this.filePath = fileName;

            this.removeToolStripMenuItem.Enabled = this.kartDriverDispParamHeader.kartDriverDispParamNrVehicles > 1;
            this.removeFromAllEntriesToolStripMenuItem.Enabled = this.kartDriverDispParamHeader.kartDriverDispParamNrCharacters > 1;
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Parent == null || e.Node.Parent == treeView1.Nodes[0])
            {
                this.propertyGrid1.SelectedObject = this.kartDriverDispParamHeader;
                this.propertyGrid1.ExpandAllGridItems();
                return;
            }

            this.propertyGrid1.SelectedObject = this.kartDriverDispParamEntry;
            int p = this.treeView1.SelectedNode.Parent.Index;
            int n = this.treeView1.SelectedNode.Index;
            this.kartDriverDispParamEntry.kartDriverDispParamCharacterYPos = this.kartDriverDispParamFloats[p][n][0];
            this.kartDriverDispParamEntry.kartDriverDispParamCharacterZPos = this.kartDriverDispParamFloats[p][n][1];
            this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat1 = this.kartDriverDispParamFloats[p][n][2];
            this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat2 = this.kartDriverDispParamFloats[p][n][3];
            this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat3 = this.kartDriverDispParamFloats[p][n][4];
            this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat4 = this.kartDriverDispParamFloats[p][n][5];
            this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat5 = this.kartDriverDispParamFloats[p][n][6];
            this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat6 = this.kartDriverDispParamFloats[p][n][7];
            this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat7 = this.kartDriverDispParamFloats[p][n][8];
            this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat8 = this.kartDriverDispParamFloats[p][n][9];
            this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat9 = this.kartDriverDispParamFloats[p][n][10];
            this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat10 = this.kartDriverDispParamFloats[p][n][11];
            this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat11 = this.kartDriverDispParamFloats[p][n][12];
            this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat12 = this.kartDriverDispParamFloats[p][n][13];
        }

        private void propertyGrid1_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
        {
            if (this.treeView1.SelectedNode.Parent == null || this.treeView1.SelectedNode.Parent.Text == "kartDriverDispParam.bin")
                return;

            int p = this.treeView1.SelectedNode.Parent.Index;
            int n = this.treeView1.SelectedNode.Index;
            this.kartDriverDispParamFloats[p][n][0] = this.kartDriverDispParamEntry.kartDriverDispParamCharacterYPos;
            this.kartDriverDispParamFloats[p][n][1] = this.kartDriverDispParamEntry.kartDriverDispParamCharacterZPos;
            this.kartDriverDispParamFloats[p][n][2] = this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat1;
            this.kartDriverDispParamFloats[p][n][3] = this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat2;
            this.kartDriverDispParamFloats[p][n][4] = this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat3;
            this.kartDriverDispParamFloats[p][n][5] = this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat4;
            this.kartDriverDispParamFloats[p][n][6] = this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat5;
            this.kartDriverDispParamFloats[p][n][7] = this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat6;
            this.kartDriverDispParamFloats[p][n][8] = this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat7;
            this.kartDriverDispParamFloats[p][n][9] = this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat8;
            this.kartDriverDispParamFloats[p][n][10] = this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat9;
            this.kartDriverDispParamFloats[p][n][11] = this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat10;
            this.kartDriverDispParamFloats[p][n][12] = this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat11;
            this.kartDriverDispParamFloats[p][n][13] = this.kartDriverDispParamEntry.kartDriverDispParamBoneFloat12;
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFile(this.filePath);
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "kartDriverDispParam.bin files (*.bin)|*.bin";
            if (save.ShowDialog() == DialogResult.OK)
            {
                SaveFile(save.FileName);
                this.filePath = save.FileName;
            }
        }

        private void SaveFile(String FileName)
        {
            EndianWriter writer = new EndianWriter((File.Open(FileName, FileMode.Create)), Endianness.BigEndian);
            this.treeView1.SelectedNode = this.treeView1.Nodes[0];
            writer.WriteInt32(this.kartDriverDispParamHeader.kartDriverDispParamNrVehicles);
            writer.WriteInt32(this.kartDriverDispParamHeader.kartDriverDispParamNrCharacters);
            foreach (List<float[]> comboFloats in this.kartDriverDispParamFloats)
            {
                foreach (float[] floats in comboFloats)
                {
                    writer.WriteFloats(floats);
                }
            }
            writer.Close();
        }

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void Form1_DragDrop(object sender, DragEventArgs e)
        {
            string[] FileList = (string[])e.Data.GetData(DataFormats.FileDrop, false);
            if (FileList != null)
                OpenFile(FileList[0]);
        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                this.treeView1.SelectedNode = e.Node;
        }

        private List<ToolStripMenuItem> GetContextMenuItems(ToolStripItemCollection items)
        {
            List<ToolStripMenuItem> result = new List<ToolStripMenuItem>();
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i] is ToolStripMenuItem)
                {
                    ToolStripMenuItem item = (ToolStripMenuItem)items[i];
                    result.Add(item);
                    if (item.HasDropDownItems)
                        result.AddRange(GetContextMenuItems(item.DropDownItems));
                }
            }
            return result;
        }

        private void treeView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up || e.KeyCode == Keys.Right || e.KeyCode == Keys.Left)
                return;

            Keys pressed = e.KeyCode;
            if (e.Control) pressed = pressed | Keys.Control;
            if (e.Shift) pressed = pressed | Keys.Shift;
            if (e.Alt) pressed = pressed | Keys.Alt;
            ToolStripMenuItem actionItem = new ToolStripMenuItem();
            if (this.treeView1.SelectedNode.Parent == null)
                actionItem = GetContextMenuItems(this.contextMenuStripMain.Items).Where(x => x.ShortcutKeys == pressed).FirstOrDefault();
            else if (treeView1.SelectedNode.Parent.Text == "kartDriverDispParam.bin")
                actionItem = GetContextMenuItems(this.contextMenuStripVehicle.Items).Where(x => x.ShortcutKeys == pressed).FirstOrDefault();
            else
                actionItem = GetContextMenuItems(this.contextMenuStripCharacter.Items).Where(x => x.ShortcutKeys == pressed).FirstOrDefault();

            if (actionItem != null)
                actionItem.PerformClick();
            e.SuppressKeyPress = true;
        }

        XmlWriterSettings xmlWriterSettings = new XmlWriterSettings()
        {
            Indent = true,
        };

        private void WriteXmlKartDriverDispParam(XmlWriter writer)
        {
            writer.WriteStartElement("kartDriverDispParam");
            for (int i = 0; i < treeView1.Nodes[0].Nodes.Count; i++)
            {
                WriteXmlKartDriverDispParamVehicle(writer, i);
            }
            writer.WriteEndElement();
        }
        private void WriteXmlKartDriverDispParamVehicle(XmlWriter writer, int i)
        {
            writer.WriteStartElement("VehicleEntry");
            writer.WriteAttributeString("name", this.treeView1.Nodes[0].Nodes[i].Text);
            for (int j = 0; j < this.treeView1.Nodes[0].Nodes[i].Nodes.Count; j++)
            {
                WriteXmlKartDriverDispParamCharacter(writer, i, j);
            }
            writer.WriteEndElement();
        }
        private void WriteXmlKartDriverDispParamCharacter(XmlWriter writer, int i, int j)
        {
            writer.WriteStartElement("CharacterEntry");
            writer.WriteAttributeString("name", this.treeView1.Nodes[0].Nodes[i].Nodes[j].Text);
            writer.WriteStartElement("CharacterYPosition");
            writer.WriteValue(this.kartDriverDispParamFloats[i][j][0]);
            writer.WriteEndElement();
            writer.WriteStartElement("CharacterZPosition");
            writer.WriteValue(this.kartDriverDispParamFloats[i][j][1]);
            writer.WriteEndElement();
            writer.WriteStartElement("BoneFloat1");
            writer.WriteValue(this.kartDriverDispParamFloats[i][j][2]);
            writer.WriteEndElement();
            writer.WriteStartElement("BoneFloat2");
            writer.WriteValue(this.kartDriverDispParamFloats[i][j][3]);
            writer.WriteEndElement();
            writer.WriteStartElement("BoneFloat3");
            writer.WriteValue(this.kartDriverDispParamFloats[i][j][4]);
            writer.WriteEndElement();
            writer.WriteStartElement("BoneFloat4");
            writer.WriteValue(this.kartDriverDispParamFloats[i][j][5]);
            writer.WriteEndElement();
            writer.WriteStartElement("BoneFloat5");
            writer.WriteValue(this.kartDriverDispParamFloats[i][j][6]);
            writer.WriteEndElement();
            writer.WriteStartElement("BoneFloat6");
            writer.WriteValue(this.kartDriverDispParamFloats[i][j][7]);
            writer.WriteEndElement();
            writer.WriteStartElement("BoneFloat7");
            writer.WriteValue(this.kartDriverDispParamFloats[i][j][8]);
            writer.WriteEndElement();
            writer.WriteStartElement("BoneFloat8");
            writer.WriteValue(this.kartDriverDispParamFloats[i][j][9]);
            writer.WriteEndElement();
            writer.WriteStartElement("BoneFloat9");
            writer.WriteValue(this.kartDriverDispParamFloats[i][j][10]);
            writer.WriteEndElement();
            writer.WriteStartElement("BoneFloat10");
            writer.WriteValue(this.kartDriverDispParamFloats[i][j][11]);
            writer.WriteEndElement();
            writer.WriteStartElement("BoneFloat11");
            writer.WriteValue(this.kartDriverDispParamFloats[i][j][12]);
            writer.WriteEndElement();
            writer.WriteStartElement("BoneFloat12");
            writer.WriteValue(this.kartDriverDispParamFloats[i][j][13]);
            writer.WriteEndElement();
            writer.WriteEndElement();
        }

        private void ExportXmlDialog(int type)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "XML files (*.xml)|*.xml";
            switch (type)
            {
                case 0: // Whole file
                    save.FileName = "kartDriverDispParam.xml";
                    break;

                case 1: // Vehicle entry
                    save.FileName = this.treeView1.SelectedNode.Text + ".xml";
                    break;

                case 2: // Character entry
                    save.FileName = this.treeView1.SelectedNode.Parent.Text + "+" + this.treeView1.SelectedNode.Text + ".xml";
                    break;
            }

            if (save.ShowDialog() != DialogResult.OK)
                return;

            XmlWriter writer = XmlWriter.Create(save.FileName, this.xmlWriterSettings);
            writer.WriteStartDocument();
            switch (type)
            {
                case 0: // Whole file
                    WriteXmlKartDriverDispParam(writer);
                    break;

                case 1: // Vehicle entry
                    WriteXmlKartDriverDispParamVehicle(writer, this.treeView1.SelectedNode.Index);
                    break;

                case 2: // Character entry
                    WriteXmlKartDriverDispParamCharacter(writer, this.treeView1.SelectedNode.Parent.Index, this.treeView1.SelectedNode.Index);
                    break;
            }
            writer.WriteEndDocument();
            writer.Close();
        }

        private bool SComp(string s1, string s2)
        {
            return string.Equals(s1, s2, StringComparison.OrdinalIgnoreCase);
        }

        private void ReadXmlkartDriverDispParam(XmlReader reader)
        {
            while (reader.Read())
            {
                if (reader.NodeType == XmlNodeType.Element && SComp(reader.Name, "kartDriverDispParam"))
                {
                    while (reader.Read())
                    {
                        if (reader.NodeType != XmlNodeType.Element)
                            continue;

                        for (int i = 0; i < this.treeView1.Nodes[0].Nodes.Count; i++)
                        {
                            ReadXmlKartDriverDispParamVehicle(reader, i);
                        }
                    }
                }
                else if (reader.NodeType == XmlNodeType.EndElement && SComp(reader.Name, "kartDriverDispParam"))
                    goto breakReader;
            }
        breakReader:;
        }

        private void ReadXmlKartDriverDispParamVehicle(XmlReader reader, int i)
        {
            while (reader.Read())
            {
                if (reader.NodeType == XmlNodeType.Element && SComp(reader.Name, "VehicleEntry"))
                {
                    for (int j = 0; j < this.treeView1.Nodes[0].Nodes[i].Nodes.Count; j++)
                    {
                        ReadXmlKartDriverDispParamCharacter(reader, i, j);
                    }
                }
                else if (reader.NodeType == XmlNodeType.EndElement && SComp(reader.Name, "VehicleEntry"))
                    goto breakReader;
            }
        breakReader:;
        }

        private void ReadXmlKartDriverDispParamCharacter(XmlReader reader, int i, int j)
        {
            while (reader.Read())
            {
                if (reader.NodeType != XmlNodeType.Element && SComp(reader.Name, "CharacterEntry"))
                    continue;
                
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element)
                    {
                        if (SComp(reader.Name, "CharacterYPosition"))
                            this.kartDriverDispParamFloats[i][j][0] = reader.ReadElementContentAsFloat();
                        else if (SComp(reader.Name, "CharacterZPosition"))
                            this.kartDriverDispParamFloats[i][j][1] = reader.ReadElementContentAsFloat();
                        else if (SComp(reader.Name, "BoneFloat1"))
                            this.kartDriverDispParamFloats[i][j][2] = reader.ReadElementContentAsFloat();
                        else if (SComp(reader.Name, "BoneFloat2"))
                            this.kartDriverDispParamFloats[i][j][3] = reader.ReadElementContentAsFloat();
                        else if (SComp(reader.Name, "BoneFloat3"))
                            this.kartDriverDispParamFloats[i][j][4] = reader.ReadElementContentAsFloat();
                        else if (SComp(reader.Name, "BoneFloat4"))
                            this.kartDriverDispParamFloats[i][j][5] = reader.ReadElementContentAsFloat();
                        else if (SComp(reader.Name, "BoneFloat5"))
                            this.kartDriverDispParamFloats[i][j][6] = reader.ReadElementContentAsFloat();
                        else if (SComp(reader.Name, "BoneFloat6"))
                            this.kartDriverDispParamFloats[i][j][7] = reader.ReadElementContentAsFloat();
                        else if (SComp(reader.Name, "BoneFloat7"))
                            this.kartDriverDispParamFloats[i][j][8] = reader.ReadElementContentAsFloat();
                        else if (SComp(reader.Name, "BoneFloat8"))
                            this.kartDriverDispParamFloats[i][j][9] = reader.ReadElementContentAsFloat();
                        else if (SComp(reader.Name, "BoneFloat9"))
                            this.kartDriverDispParamFloats[i][j][10] = reader.ReadElementContentAsFloat();
                        else if (SComp(reader.Name, "BoneFloat10"))
                            this.kartDriverDispParamFloats[i][j][11] = reader.ReadElementContentAsFloat();
                        else if (SComp(reader.Name, "BoneFloat11"))
                            this.kartDriverDispParamFloats[i][j][12] = reader.ReadElementContentAsFloat();
                        else if (SComp(reader.Name, "BoneFloat12"))
                            this.kartDriverDispParamFloats[i][j][13] = reader.ReadElementContentAsFloat();
                    }
                    else if (reader.NodeType == XmlNodeType.EndElement && SComp(reader.Name, "CharacterEntry"))
                        goto breakReader;
                }
            }
        breakReader:;
        }

        private void ReplaceXmlDialog(int type)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "XML files (*.xml)|*.xml";
            if (open.ShowDialog() != DialogResult.OK)
                return;

            XmlReader reader = XmlReader.Create(open.FileName);
            switch (type)
            {
                case 0: // Whole file
                    ReadXmlkartDriverDispParam(reader);
                    break;

                case 1: // Vehicle entry
                    ReadXmlKartDriverDispParamVehicle(reader, this.treeView1.SelectedNode.Index);
                    break;

                case 2: // Character entry
                    ReadXmlKartDriverDispParamCharacter(reader, this.treeView1.SelectedNode.Parent.Index, this.treeView1.SelectedNode.Index);
                    TreeNode n = this.treeView1.SelectedNode;
                    this.treeView1.SelectedNode = this.treeView1.Nodes[0];
                    this.treeView1.SelectedNode = n;
                    break;
            }
            reader.Close();
        }

        private void exportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExportXmlDialog(0);
        }

        private void exportToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ExportXmlDialog(1);
        }

        private void exportToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            ExportXmlDialog(2);
        }

        private void replaceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReplaceXmlDialog(0);
        }

        private void replaceToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ReplaceXmlDialog(1);
        }

        private void replaceToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            ReplaceXmlDialog(2);
        }

        private void exportAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.Description = "Select the folder where you want to extract all the files.\nWARNING: existing files will be overwritten.";
            if (fbd.ShowDialog() != DialogResult.OK)
                return;

            for (int i = 0; i < this.treeView1.Nodes[0].Nodes.Count; i++)
            {
                for (int j = 0; j < this.treeView1.Nodes[0].Nodes[i].Nodes.Count; j++)
                {
                    XmlWriter writer = XmlWriter.Create(Path.Combine(fbd.SelectedPath, this.treeView1.Nodes[0].Nodes[i].Text + "+" + this.treeView1.Nodes[0].Nodes[i].Nodes[j].Text + ".xml"), this.xmlWriterSettings);
                    writer.WriteStartDocument();
                    WriteXmlKartDriverDispParamCharacter(writer, i, j);
                    writer.WriteEndDocument();
                    writer.Close();
                }
            }
        }

        private void exportAllToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.Description = "Select the folder where you want to extract all the files.\nWARNING: existing files will be overwritten.";
            if (fbd.ShowDialog() != DialogResult.OK)
                return;

            for (int i = 0; i < this.treeView1.SelectedNode.Nodes.Count; i++)
            {
                XmlWriter writer = XmlWriter.Create(Path.Combine(fbd.SelectedPath, this.treeView1.SelectedNode.Text + "+" + this.treeView1.SelectedNode.Nodes[i].Text + ".xml"), this.xmlWriterSettings);
                writer.WriteStartDocument();
                WriteXmlKartDriverDispParamCharacter(writer, this.treeView1.SelectedNode.Index, i);
                writer.WriteEndDocument();
                writer.Close();
            }
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.treeView1.Nodes[0].Nodes.Add("Vehicle #" + (this.treeView1.Nodes[0].Nodes.Count + 1).ToString());
            List<float[]> newValues = new List<float[]>();
            foreach (TreeNode n in this.treeView1.Nodes[0].Nodes[0].Nodes)
            {
                this.treeView1.Nodes[0].LastNode.Nodes.Add(new TreeNode(n.Text));
                this.treeView1.Nodes[0].LastNode.LastNode.ContextMenuStrip = this.contextMenuStripCharacter;
                newValues.Add(new float[14]);
            }
            this.treeView1.Nodes[0].LastNode.ContextMenuStrip = contextMenuStripVehicle;
            this.kartDriverDispParamFloats.Add(newValues);
            this.kartDriverDispParamHeader.kartDriverDispParamNrVehicles++;
            this.treeView1.SelectedNode = this.treeView1.Nodes[0].Nodes[0];
            this.treeView1.SelectedNode = this.treeView1.Nodes[0];
            this.removeToolStripMenuItem.Enabled = true;
        }

        private void addNewCharacterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < this.treeView1.Nodes[0].Nodes.Count; i++)
            {
                this.treeView1.Nodes[0].Nodes[i].Nodes.Add("Character #" + (this.treeView1.Nodes[0].Nodes[0].Nodes.Count).ToString());
                this.treeView1.Nodes[0].Nodes[i].LastNode.ContextMenuStrip = this.contextMenuStripCharacter;
                this.kartDriverDispParamFloats[i].Add(new float[14]);
            }
            this.kartDriverDispParamHeader.kartDriverDispParamNrCharacters++;
            this.treeView1.SelectedNode = this.treeView1.Nodes[0].Nodes[0];
            this.treeView1.SelectedNode = this.treeView1.Nodes[0];
            this.removeFromAllEntriesToolStripMenuItem.Enabled = true;
        }

        private void removeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.kartDriverDispParamFloats.Remove(this.kartDriverDispParamFloats[this.treeView1.SelectedNode.Index]);
            this.treeView1.SelectedNode.Remove();
            this.kartDriverDispParamHeader.kartDriverDispParamNrVehicles--;
            if (this.kartDriverDispParamHeader.kartDriverDispParamNrVehicles <= 1)
                this.removeToolStripMenuItem.Enabled = false;
        }

        private void removeFromAllEntriesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < kartDriverDispParamHeader.kartDriverDispParamNrVehicles; i++)
            {
                this.kartDriverDispParamFloats[i].Remove(this.kartDriverDispParamFloats[i][this.treeView1.SelectedNode.Index]);
                this.treeView1.Nodes[0].Nodes[i].Nodes[this.treeView1.SelectedNode.Index].Remove();
            }
            this.kartDriverDispParamHeader.kartDriverDispParamNrCharacters--;
            if (this.kartDriverDispParamHeader.kartDriverDispParamNrCharacters == 1)
                this.removeFromAllEntriesToolStripMenuItem.Enabled = false;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This program was made by Atlas. It allows you to modify Mario Kart Wii's kartDriverDispParam.bin file.\n\nAssembly version: " + assemblyVersion + "\n\n" + EULA, "About kartDriverDispParam.bin Editor", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CTWiikiPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://wiki.tockdom.com/wiki/kartDriverDispParam.bin_Editor");
        }
    }
}
