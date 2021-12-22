using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using WeevilFlux.MiniJson;
using DiscordRPC;

namespace WeevilFlux
{
    public partial class Form1 : Form
    {

        public static DiscordRpcClient client;

        public Form1()
        {
            CheckForIllegalCrossThreadCalls = false;
            HttpWebRequest.DefaultWebProxy = new WebProxy();
            ServicePointManager.Expect100Continue = false;
            InitializeComponent();

            Initialize();
            weevilObj.Movie = "https://bw-ps.com/BWClient2018/bwscripts/weevdefoutput2.swf?" + new Random().Next().ToString();
        }

        private void Initialize()
        {
            client = new DiscordRpcClient("792883050533879818");
            client.Initialize();

            client.SetPresence(new RichPresence()
            {
                Details = "Menu: Login",
                State = "Hover to see my actions.",
                Assets = new Assets()
                {
                     LargeImageKey = "mulch_icon_512x512",
                     LargeImageText = "Recent Action: Just started WeevilFlux!"
                },
                Timestamps = Timestamps.Now
            });
        }

        private async void ClsButtonBlue1_Click(object sender, EventArgs e)
        {
            if(clsButtonBlue1.Text == "Login")
            {
                if(string.IsNullOrEmpty(user.Text) || string.IsNullOrEmpty(pass.Text))
                {
                    MessageBox.Show("Please fill out all fields!", "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                clsButtonBlue1.Text = "Please Wait...";
                await AsyncApis.BotLogin(user.Text, pass.Text)
                    .ContinueWith(delegate {
                        if (!AsyncApis.LoggedIn) clsButtonBlue1.Text = "Login";
                        else
                        {
                            clsButtonBlue1.Text = "Logout";
                            def.Text = AsyncApis.WeevilDef;
                            defLbl.Text = "Current Def: " + AsyncApis.WeevilDef;
                            pdefLbl.Text = "Preview Def: " + AsyncApis.WeevilDef;
                            try { weevilObj.CallFunction("<invoke name=\"updateWeevilDefinition\" returntype=\"xml\"><arguments><string>" + AsyncApis.WeevilDef + "</string></arguments></invoke>"); }
                            catch (Exception) { RefreshSwf(); }
                            client.SetPresence(new RichPresence()
                            {
                                Details = "Menu: Login",
                                State = "Hover to see my actions.",
                                Assets = new Assets()
                                {
                                    LargeImageKey = "mulch_icon_512x512",
                                    LargeImageText = $"Recent Action: Logged into '{user.Text}'!"
                                },
                                Timestamps = Timestamps.Now
                            });
                        }
                    });
            }
            else if (clsButtonBlue1.Text == "Logout")
            {
                AsyncApis.WeevilName = "";
                AsyncApis.WeevilPassword = "";
                AsyncApis.WeevilIdx = "";
                AsyncApis.WeevilDef = "";
                AsyncApis.Tycoon = "";
                AsyncApis.LoginKey = "";
                AsyncApis.UserCookies = "";
                AsyncApis.LoggedIn = false;
                clsButtonBlue1.Text = "Login";
                defLbl.Text = "Current Def: 0";
                pdefLbl.Text = "Preview Def: 0";
                RefreshSwf();
                MessageBox.Show("Successfully logged out.", "WeevilFlux | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void RefreshSwf()
        {
            weevilObj.Movie = "https://bw-ps.com/BWClient2018/bwscripts/weevdefoutput2.swf?" + new Random().Next().ToString();
            weevilObj.Refresh();
            pdefLbl.Text = "Preview Def: 0";
        }

        private async void ClsButtonGreen1_Click(object sender, EventArgs e)
        {
            if(AsyncApis.LoggedIn)
            {
                if(clsButtonGreen1.Text == "Add" && MessageBox.Show("Are you sure you would like to add yourself to your buddy list?", "WeevilFlux | Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    clsButtonGreen1.Text = "Adding...";
                    await AsyncApis.SendFriendRequest()
                        .ContinueWith(delegate { clsButtonGreen1.Text = "Execute";
                            client.SetPresence(new RichPresence()
                            {
                                Details = "Menu: Misc",
                                State = "Hover to see my actions.",
                                Assets = new Assets()
                                {
                                    LargeImageKey = "mulch_icon_512x512",
                                    LargeImageText = $"Recent Action: Attempted to add myself on '{AsyncApis.WeevilName}'!"
                                },
                                Timestamps = Timestamps.Now
                            });
                        });
                }
            }
            else
                MessageBox.Show("Please login in order to use this function.", "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void ClsButtonOrange1_Click(object sender, EventArgs e)
        {
            if(AsyncApis.LoggedIn)
            {
                if(clsButtonOrange1.Text == "Earn Daily Mulch")
                {
                    clsButtonOrange1.Text = "Earning...";
                    await AsyncApis.EarnMulchFromMushrooms()
                        .ContinueWith(delegate { clsButtonOrange1.Text = "Earn Daily Mulch";
                            client.SetPresence(new RichPresence()
                            {
                                Details = "Menu: Misc",
                                State = "Hover to see my actions.",
                                Assets = new Assets()
                                {
                                    LargeImageKey = "mulch_icon_512x512",
                                    LargeImageText = $"Recent Action: Attempted to earn daily mulch from mushrooms on '{AsyncApis.WeevilName}'!"
                                },
                                Timestamps = Timestamps.Now
                            });
                        });
                }
            }
            else
                MessageBox.Show("Please login in order to use this function.", "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void ClsButtonGrey1_Click(object sender, EventArgs e)
        {
            if(AsyncApis.LoggedIn)
            {
                if(clsButtonGrey1.Text == "Earn Daily Xp")
                {
                    if(AsyncApis.Tycoon == "1")
                    {
                        clsButtonGrey1.Text = "Earning...";
                        await AsyncApis.EarnXpFromMushrooms()
                            .ContinueWith(delegate { clsButtonGrey1.Text = "Earn Daily Xp";
                                client.SetPresence(new RichPresence()
                                {
                                    Details = "Menu: Misc",
                                    State = "Hover to see my actions.",
                                    Assets = new Assets()
                                    {
                                        LargeImageKey = "mulch_icon_512x512",
                                        LargeImageText = $"Recent Action: Attempted to earn daily xp from mushrooms on '{AsyncApis.WeevilName}'!"
                                    },
                                    Timestamps = Timestamps.Now
                                });
                            });
                    }
                    else
                        MessageBox.Show("You need to be a BinTycoon to use this function.", "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
                MessageBox.Show("Please login in order to use this function.", "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ClsButtonBlue2_Click(object sender, EventArgs e)
        {
            if (Int64.TryParse(def.Text, out long result))
            {
                pdefLbl.Text = "Preview Def: " + def.Text;
                try { weevilObj.CallFunction("<invoke name=\"updateWeevilDefinition\" returntype=\"xml\"><arguments><string>" + def.Text + "</string></arguments></invoke>"); }
                catch(Exception) { RefreshSwf(); }
                client.SetPresence(new RichPresence()
                {
                    Details = "Menu: Misc",
                    State = "Hover to see my actions.",
                    Assets = new Assets()
                    {
                        LargeImageKey = "mulch_icon_512x512",
                        LargeImageText = $"Recent Action: Previewing def '{def.Text}'!"
                    },
                    Timestamps = Timestamps.Now
                });
            }
            else
                MessageBox.Show("Please enter a valid def.", "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void ClsButtonBlue3_Click(object sender, EventArgs e)
        {
            if(AsyncApis.LoggedIn)
            {
                if(clsButtonBlue3.Text == "Haxorize")
                {
                    if (Int64.TryParse(def.Text, out long result))
                    {
                        clsButtonBlue3.Text = "Haxorizing...";
                        if (await AsyncApis.HaxorizeWeevilDef(def.Text))
                        {
                            AsyncApis.WeevilDef = def.Text;
                            defLbl.Text = "Current Def: " + def.Text;
                            pdefLbl.Text = "Preview Def: " + def.Text;
                            try { weevilObj.CallFunction("<invoke name=\"updateWeevilDefinition\" returntype=\"xml\"><arguments><string>" + def.Text + "</string></arguments></invoke>"); }
                            catch (Exception) { RefreshSwf(); }
                            MessageBox.Show("Successfully updated weevil def. Please relog to see changes.", "WeevilFlux | Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            client.SetPresence(new RichPresence()
                            {
                                Details = "Menu: Misc",
                                State = "Hover to see my actions.",
                                Assets = new Assets()
                                {
                                    LargeImageKey = "mulch_icon_512x512",
                                    LargeImageText = $"Recent Action: Haxorized def on '{AsyncApis.WeevilName}' to '{def.Text}'!"
                                },
                                Timestamps = Timestamps.Now
                            });
                        }
                        else
                            MessageBox.Show("Error in changing weevil def.", "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        clsButtonBlue3.Text = "Haxorize";
                    }
                    else
                        MessageBox.Show("Please enter a valid def.", "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
                MessageBox.Show("Please login in order to use this function.", "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void PictureBox1_Click(object sender, EventArgs e)
        {
            if(!string.IsNullOrEmpty(WeevilDefinition.DecompileWeevilDef(def.Text)))
            {
                Dictionary<string, object> defData = (Dictionary<string, object>)Json.Deserialize(WeevilDefinition.DecompileWeevilDef(def.Text));
                defData["AntennaType"] = 10;
                def.Text = WeevilDefinition.CompileWeevilDef(Json.Serialize(defData));
                pdefLbl.Text = "Preview Def: " + def.Text;
                try { weevilObj.CallFunction("<invoke name=\"updateWeevilDefinition\" returntype=\"xml\"><arguments><string>" + def.Text + "</string></arguments></invoke>"); }
                catch (Exception) { RefreshSwf(); }
            }
        }

        private void PictureBox2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(WeevilDefinition.DecompileWeevilDef(def.Text)))
            {
                Dictionary<string, object> defData = (Dictionary<string, object>)Json.Deserialize(WeevilDefinition.DecompileWeevilDef(def.Text));
                defData["AntennaType"] = 12;
                def.Text = WeevilDefinition.CompileWeevilDef(Json.Serialize(defData));
                pdefLbl.Text = "Preview Def: " + def.Text;
                try { weevilObj.CallFunction("<invoke name=\"updateWeevilDefinition\" returntype=\"xml\"><arguments><string>" + def.Text + "</string></arguments></invoke>"); }
                catch (Exception) { RefreshSwf(); }
            }
        }

        private void PictureBox3_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(WeevilDefinition.DecompileWeevilDef(def.Text)))
            {
                Dictionary<string, object> defData = (Dictionary<string, object>)Json.Deserialize(WeevilDefinition.DecompileWeevilDef(def.Text));
                defData["AntennaType"] = 11;
                def.Text = WeevilDefinition.CompileWeevilDef(Json.Serialize(defData));
                pdefLbl.Text = "Preview Def: " + def.Text;
                try { weevilObj.CallFunction("<invoke name=\"updateWeevilDefinition\" returntype=\"xml\"><arguments><string>" + def.Text + "</string></arguments></invoke>"); }
                catch (Exception) { RefreshSwf(); }
            }
        }

        private void PictureBox4_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(WeevilDefinition.DecompileWeevilDef(def.Text)))
            {
                Dictionary<string, object> defData = (Dictionary<string, object>)Json.Deserialize(WeevilDefinition.DecompileWeevilDef(def.Text));
                defData["AntennaType"] = 13;
                def.Text = WeevilDefinition.CompileWeevilDef(Json.Serialize(defData));
                pdefLbl.Text = "Preview Def: " + def.Text;
                try { weevilObj.CallFunction("<invoke name=\"updateWeevilDefinition\" returntype=\"xml\"><arguments><string>" + def.Text + "</string></arguments></invoke>"); }
                catch (Exception) { RefreshSwf(); }
            }
        }

        private void PictureBox5_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(WeevilDefinition.DecompileWeevilDef(def.Text)))
            {
                Dictionary<string, object> defData = (Dictionary<string, object>)Json.Deserialize(WeevilDefinition.DecompileWeevilDef(def.Text));
                defData["AntennaType"] = 14;
                def.Text = WeevilDefinition.CompileWeevilDef(Json.Serialize(defData));
                pdefLbl.Text = "Preview Def: " + def.Text;
                try { weevilObj.CallFunction("<invoke name=\"updateWeevilDefinition\" returntype=\"xml\"><arguments><string>" + def.Text + "</string></arguments></invoke>"); }
                catch (Exception) { RefreshSwf(); }
            }
        }

        private void PictureBox6_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(WeevilDefinition.DecompileWeevilDef(def.Text)))
            {
                Dictionary<string, object> defData = (Dictionary<string, object>)Json.Deserialize(WeevilDefinition.DecompileWeevilDef(def.Text));
                defData["AntennaType"] = 16;
                def.Text = WeevilDefinition.CompileWeevilDef(Json.Serialize(defData));
                pdefLbl.Text = "Preview Def: " + def.Text;
                try { weevilObj.CallFunction("<invoke name=\"updateWeevilDefinition\" returntype=\"xml\"><arguments><string>" + def.Text + "</string></arguments></invoke>"); }
                catch (Exception) { RefreshSwf(); }
            }
        }

        private void PictureBox7_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(WeevilDefinition.DecompileWeevilDef(def.Text)))
            {
                Dictionary<string, object> defData = (Dictionary<string, object>)Json.Deserialize(WeevilDefinition.DecompileWeevilDef(def.Text));
                defData["AntennaType"] = 15;
                def.Text = WeevilDefinition.CompileWeevilDef(Json.Serialize(defData));
                pdefLbl.Text = "Preview Def: " + def.Text;
                try { weevilObj.CallFunction("<invoke name=\"updateWeevilDefinition\" returntype=\"xml\"><arguments><string>" + def.Text + "</string></arguments></invoke>"); }
                catch (Exception) { RefreshSwf(); }
            }
        }

        private void PictureBox8_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(WeevilDefinition.DecompileWeevilDef(def.Text)))
            {
                Dictionary<string, object> defData = (Dictionary<string, object>)Json.Deserialize(WeevilDefinition.DecompileWeevilDef(def.Text));
                defData["LegsType"] = 3;
                def.Text = WeevilDefinition.CompileWeevilDef(Json.Serialize(defData));
                pdefLbl.Text = "Preview Def: " + def.Text;
                try { weevilObj.CallFunction("<invoke name=\"updateWeevilDefinition\" returntype=\"xml\"><arguments><string>" + def.Text + "</string></arguments></invoke>"); }
                catch (Exception) { RefreshSwf(); }
            }
        }

        private void PictureBox9_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(WeevilDefinition.DecompileWeevilDef(def.Text)))
            {
                Dictionary<string, object> defData = (Dictionary<string, object>)Json.Deserialize(WeevilDefinition.DecompileWeevilDef(def.Text));
                defData["LegsType"] = 2;
                def.Text = WeevilDefinition.CompileWeevilDef(Json.Serialize(defData));
                pdefLbl.Text = "Preview Def: " + def.Text;
                try { weevilObj.CallFunction("<invoke name=\"updateWeevilDefinition\" returntype=\"xml\"><arguments><string>" + def.Text + "</string></arguments></invoke>"); }
                catch (Exception) { RefreshSwf(); }
            }
        }

        private void PictureBox10_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(WeevilDefinition.DecompileWeevilDef(def.Text)))
            {
                Dictionary<string, object> defData = (Dictionary<string, object>)Json.Deserialize(WeevilDefinition.DecompileWeevilDef(def.Text));
                defData["LegsType"] = 4;
                def.Text = WeevilDefinition.CompileWeevilDef(Json.Serialize(defData));
                pdefLbl.Text = "Preview Def: " + def.Text;
                try { weevilObj.CallFunction("<invoke name=\"updateWeevilDefinition\" returntype=\"xml\"><arguments><string>" + def.Text + "</string></arguments></invoke>"); }
                catch (Exception) { RefreshSwf(); }
            }
        }

        private void PictureBox11_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(WeevilDefinition.DecompileWeevilDef(def.Text)))
            {
                Dictionary<string, object> defData = (Dictionary<string, object>)Json.Deserialize(WeevilDefinition.DecompileWeevilDef(def.Text));
                defData["LegsType"] = 5;
                def.Text = WeevilDefinition.CompileWeevilDef(Json.Serialize(defData));
                pdefLbl.Text = "Preview Def: " + def.Text;
                try { weevilObj.CallFunction("<invoke name=\"updateWeevilDefinition\" returntype=\"xml\"><arguments><string>" + def.Text + "</string></arguments></invoke>"); }
                catch (Exception) { RefreshSwf(); }
            }
        }

        private void PictureBox12_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(WeevilDefinition.DecompileWeevilDef(def.Text)))
            {
                Dictionary<string, object> defData = (Dictionary<string, object>)Json.Deserialize(WeevilDefinition.DecompileWeevilDef(def.Text));
                defData["LegsType"] = 1;
                def.Text = WeevilDefinition.CompileWeevilDef(Json.Serialize(defData));
                pdefLbl.Text = "Preview Def: " + def.Text;
                try { weevilObj.CallFunction("<invoke name=\"updateWeevilDefinition\" returntype=\"xml\"><arguments><string>" + def.Text + "</string></arguments></invoke>"); }
                catch (Exception) { RefreshSwf(); }
            }
        }

        private void ClsButtonBlue4_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(pdefLbl.Text.Split(':')[1].Replace(" ", ""));
            form2.ShowDialog();
        }

        private void VitalityTabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch(vitalityTabControl1.SelectedIndex)
            {
                case 0:
                    client.SetPresence(new RichPresence()
                    {
                        Details = "Menu: Login",
                        State = "Hover to see my actions.",
                        Assets = new Assets()
                        {
                            LargeImageKey = "mulch_icon_512x512",
                            LargeImageText = "Recent Action: Switched to Login menu!"
                        },
                        Timestamps = Timestamps.Now
                    });
                    return;
                case 1:
                    client.SetPresence(new RichPresence()
                    {
                        Details = "Menu: Misc",
                        State = "Hover to see my actions.",
                        Assets = new Assets()
                        {
                            LargeImageKey = "mulch_icon_512x512",
                            LargeImageText = "Recent Action: Switched to Misc menu!"
                        },
                        Timestamps = Timestamps.Now
                    });
                    return;
                case 2:
                    client.SetPresence(new RichPresence()
                    {
                        Details = "Menu: Def",
                        State = "Hover to see my actions.",
                        Assets = new Assets()
                        {
                            LargeImageKey = "mulch_icon_512x512",
                            LargeImageText = "Recent Action: Switched to Def menu!"
                        },
                        Timestamps = Timestamps.Now
                    });
                    return;
                case 3:
                    client.SetPresence(new RichPresence()
                    {
                        Details = "Menu: Garden",
                        State = "Hover to see my actions.",
                        Assets = new Assets()
                        {
                            LargeImageKey = "mulch_icon_512x512",
                            LargeImageText = "Recent Action: Switched to Garden menu!"
                        },
                        Timestamps = Timestamps.Now
                    });
                    return;
                case 4:
                    client.SetPresence(new RichPresence()
                    {
                        Details = "Menu: WeevilInfo",
                        State = "Hover to see my actions.",
                        Assets = new Assets()
                        {
                            LargeImageKey = "mulch_icon_512x512",
                            LargeImageText = "Recent Action: Switched to WeevilInfo menu!"
                        },
                        Timestamps = Timestamps.Now
                    });
                    return;
                default:
                    return;
            }
        }

        private async void ClsButtonBlue5_Click(object sender, EventArgs e)
        {
            if(AsyncApis.LoggedIn)
            {
                if(clsButtonBlue5.Text == "Get Plant Stats")
                {
                    plants.Items.Clear();
                    clsButtonBlue5.Text = "Getting Stats...";
                    List<string> plantList = await AsyncApis.GetPlantStats();

                    if (plantList.Count <= 0)
                        plants.Items.Add("No plants found.");
                    else
                        foreach(string plant in plantList)
                            plants.Items.Add(plant);
                    clsButtonBlue5.Text = "Get Plant Stats";
                    client.SetPresence(new RichPresence()
                    {
                        Details = "Menu: Garden",
                        State = "Hover to see my actions.",
                        Assets = new Assets()
                        {
                            LargeImageKey = "mulch_icon_512x512",
                            LargeImageText = "Recent Action: Checked my plant stats!"
                        },
                        Timestamps = Timestamps.Now
                    });
                }
            }
            else
                MessageBox.Show("Please login in order to use this function.", "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void ClsButtonBlue6_Click(object sender, EventArgs e)
        {
            if(AsyncApis.LoggedIn)
            {
                if(clsButtonBlue6.Text == "Harvest 1 by 1")
                {
                    if (plants.Items.Count <= 0)
                        MessageBox.Show("Please click the 'Get Plant Stats' button in order to continue using this tool", "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else
                    {
                        int plantcount = plants.Items.Count;
                        int amtharvested = 0;
                        clsButtonBlue6.Text = "Harvesting...";
                        for(int i = 0; i < plants.Items.Count; i++)
                        {
                            plants.SelectedIndex = i; // for animation
                            if(plants.Items[i].ToString().Contains("HARVESTABLE"))
                                if (await AsyncApis.HarvestPlant(plants.Items[i].ToString().Split(':')[1].Split('|')[0]))
                                    amtharvested++;
                        }
                        plants.Items.Clear();
                        List<string> plantList = await AsyncApis.GetPlantStats();

                        if (plantList.Count <= 0)
                            plants.Items.Add("No plants found.");
                        else
                            foreach(string plant in plantList)
                                plants.Items.Add(plant);

                        clsButtonBlue6.Text = "Harvest 1 by 1";
                        client.SetPresence(new RichPresence()
                        {
                            Details = "Menu: Garden",
                            State = "Hover to see my actions.",
                            Assets = new Assets()
                            {
                                LargeImageKey = "mulch_icon_512x512",
                                LargeImageText = $"Recent Action: Harvested {amtharvested}/{plantcount} of my plants!"
                            },
                            Timestamps = Timestamps.Now
                        });
                        MessageBox.Show($"Successfully harvested {amtharvested}/{plantcount} plants!", "WeevilFlux | Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            else
                MessageBox.Show("Please login in order to use this function.", "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void ClsButtonBlue7_Click(object sender, EventArgs e)
        {
            if(AsyncApis.LoggedIn)
            {
                if(clsButtonBlue7.Text == "Bring Dead To Life")
                {
                    if(plants.Items.Count <= 0)
                        MessageBox.Show("Please click the 'Get Plant Stats' button in order to continue using this tool", "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else
                    {
                        int plantcount = 0;
                        int amtunwithered = 0;
                        clsButtonBlue7.Text = "Godding...";
                        for (int i = 0; i < plants.Items.Count; i++)
                        {
                            plants.SelectedIndex = i; // for animation
                            if (plants.Items[i].ToString().Contains("PERISHED"))
                            {
                                plantcount++;
                                if (await AsyncApis.HarvestPlant(plants.Items[i].ToString().Split(':')[1].Split('|')[0]))
                                    amtunwithered++;
                            }
                        }
                        plants.Items.Clear();
                        List<string> plantList = await AsyncApis.GetPlantStats();

                        if (plantList.Count <= 0)
                            plants.Items.Add("No plants found.");
                        else
                            foreach (string plant in plantList)
                                plants.Items.Add(plant);

                        clsButtonBlue7.Text = "Bring Dead To Life";
                        client.SetPresence(new RichPresence()
                        {
                            Details = "Menu: Garden",
                            State = "Hover to see my actions.",
                            Assets = new Assets()
                            {
                                LargeImageKey = "mulch_icon_512x512",
                                LargeImageText = $"Recent Action: Brought {amtunwithered}/{plantcount} of my dead plants back to life!"
                            },
                            Timestamps = Timestamps.Now
                        });
                        MessageBox.Show($"Successfully brought {amtunwithered}/{plantcount} plants back to life. You can now harvest them!", "WeevilFlux | Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            else
                MessageBox.Show("Please login in order to use this function.", "WeevilFlux | Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
